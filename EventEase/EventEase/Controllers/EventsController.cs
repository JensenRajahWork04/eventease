using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using Microsoft.AspNetCore.Http;
using Azure.Storage.Blobs;
using Azure.Storage.Blobs.Models;
using System.IO;
using Microsoft.Extensions.Logging;

namespace EventEase.Controllers
{
    public class EventsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly ILogger<EventsController> _logger;

        private const string ContainerName = "event-images";

        public EventsController(ApplicationDbContext context, BlobServiceClient blobServiceClient, ILogger<EventsController> logger)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
            _logger = logger;
        }

        // GET: Events
        public async Task<IActionResult> Index(string? searchString, int? eventTypeId)
        {
            ViewData["CurrentFilter"] = searchString;

            // Pass EventTypes to the view for the filter dropdown
            ViewBag.EventTypes = new SelectList(_context.EventTypes, "EventTypeId", "Name", eventTypeId);
            ViewBag.SelectedEventType = eventTypeId;

            var eventsQuery = _context.Events
                .Include(e => e.EventType)  // JOIN so we can show the type name on cards
                .AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                var term = searchString.Trim().ToLower();
                eventsQuery = eventsQuery.Where(e =>
                    (e.Name != null && e.Name.ToLower().Contains(term)) ||
                    (e.Description != null && e.Description.ToLower().Contains(term)));
            }

            // Advanced filter: filter by EventType if one is selected
            if (eventTypeId.HasValue)
            {
                eventsQuery = eventsQuery.Where(e => e.EventTypeId == eventTypeId.Value);
            }

            return View(await eventsQuery.ToListAsync());
        }

        // GET: Events/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (@event == null) return NotFound();

            return View(@event);
        }

        // GET: Events/Create
        public IActionResult Create()
        {
            // Populate the EventType dropdown for the form
            ViewBag.EventTypeId = new SelectList(_context.EventTypes, "EventTypeId", "Name");
            return View();
        }

        // POST: Events/Create
        // UPDATED: Added EventTypeId to [Bind]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("EventId,Name,Description,StartDate,EndDate,EventTypeId")] Event @event, IFormFile imageFile)
        {
            // Tell ModelState to ignore navigation properties not present on the form.
            // Without these, EF Core model binding marks the whole model invalid
            // because Bookings and EventType are null on postback.
            ModelState.Remove("Bookings");
            ModelState.Remove("EventType");
            ModelState.Remove("ImageUrl");

            if (@event.EndDate <= @event.StartDate)
            {
                ModelState.AddModelError("EndDate", "End date must be after the start date.");
            }

            if (ModelState.IsValid)
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    var errorMessage = ValidateImageFile(imageFile);
                    if (errorMessage != null)
                    {
                        ModelState.AddModelError("imageFile", errorMessage);
                        ViewBag.EventTypeId = new SelectList(_context.EventTypes, "EventTypeId", "Name", @event.EventTypeId);
                        return View(@event);
                    }

                    var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                    await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                    string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                    var blobClient = containerClient.GetBlobClient(fileName);

                    using (var stream = imageFile.OpenReadStream())
                    {
                        await blobClient.UploadAsync(stream, true);
                    }

                    @event.ImageUrl = blobClient.Uri.ToString();
                }

                _context.Add(@event);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Event '{@event.Name}' created successfully!";
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EventTypeId = new SelectList(_context.EventTypes, "EventTypeId", "Name", @event.EventTypeId);
            return View(@event);
        }

        // GET: Events/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            // AsNoTracking is critical here — without it, EF Core holds a tracked
            // copy of this entity in memory. When the POST then calls _context.Update(),
            // EF Core gets confused having two instances of the same entity and the
            // EventTypeId change silently fails to persist.
            var @event = await _context.Events
                .AsNoTracking()
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(e => e.EventId == id);

            if (@event == null) return NotFound();

            // Pass current EventTypeId as selected value so dropdown shows correct type
            ViewBag.EventTypeId = new SelectList(
                await _context.EventTypes.ToListAsync(),
                "EventTypeId",
                "Name",
                @event.EventTypeId);

            return View(@event);
        }

        // POST: Events/Edit/5
        // UPDATED: Added EventTypeId to [Bind]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("EventId,Name,Description,StartDate,EndDate,ImageUrl,EventTypeId")] Event @event, IFormFile imageFile)
        {
            if (id != @event.EventId) return NotFound();

            // Same as Create — ignore navigation properties not on the form
            ModelState.Remove("Bookings");
            ModelState.Remove("EventType");

            if (@event.EndDate <= @event.StartDate)
            {
                ModelState.AddModelError("EndDate", "End date must be after the start date.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    if (imageFile != null && imageFile.Length > 0)
                    {
                        var errorMessage = ValidateImageFile(imageFile);
                        if (errorMessage != null)
                        {
                            ModelState.AddModelError("imageFile", errorMessage);
                            ViewBag.EventTypeId = new SelectList(_context.EventTypes, "EventTypeId", "Name", @event.EventTypeId);
                            return View(@event);
                        }

                        var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                        await containerClient.CreateIfNotExistsAsync(PublicAccessType.Blob);

                        if (!string.IsNullOrEmpty(@event.ImageUrl) && @event.ImageUrl.Contains(ContainerName))
                        {
                            var oldUri = new Uri(@event.ImageUrl);
                            var oldBlobName = Path.GetFileName(oldUri.LocalPath);
                            var oldBlobClient = containerClient.GetBlobClient(oldBlobName);
                            await oldBlobClient.DeleteIfExistsAsync();
                        }

                        string fileName = Guid.NewGuid().ToString() + Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                        var newBlobClient = containerClient.GetBlobClient(fileName);

                        using (var stream = imageFile.OpenReadStream())
                        {
                            await newBlobClient.UploadAsync(stream, true);
                        }

                        @event.ImageUrl = newBlobClient.Uri.ToString();
                    }

                    _context.Update(@event);
                    await _context.SaveChangesAsync();

                    TempData["SuccessMessage"] = "Event updated successfully!";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!EventExists(@event.EventId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            ViewBag.EventTypeId = new SelectList(_context.EventTypes, "EventTypeId", "Name", @event.EventTypeId);
            return View(@event);
        }

        // GET: Events/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var @event = await _context.Events
                .Include(e => e.Bookings)
                .Include(e => e.EventType)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (@event == null) return NotFound();

            ViewBag.HasBookings = @event.Bookings != null && @event.Bookings.Any();

            return View(@event);
        }

        // POST: Events/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var currentEvent = await _context.Events
                .Include(e => e.Bookings)
                .FirstOrDefaultAsync(m => m.EventId == id);

            if (currentEvent != null)
            {
                if (currentEvent.Bookings != null && currentEvent.Bookings.Any())
                {
                    TempData["ErrorMessage"] = $"Cannot delete '{currentEvent.Name}' because it has {currentEvent.Bookings.Count} active booking(s). Please cancel the bookings first.";
                    return RedirectToAction(nameof(Index));
                }

                if (!string.IsNullOrEmpty(currentEvent.ImageUrl) && currentEvent.ImageUrl.Contains(ContainerName))
                {
                    try
                    {
                        var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                        var uri = new Uri(currentEvent.ImageUrl);
                        var blobName = Path.GetFileName(uri.LocalPath);
                        var blobClient = containerClient.GetBlobClient(blobName);
                        await blobClient.DeleteIfExistsAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Failed to delete blob {ImageUrl} during event deletion.", currentEvent.ImageUrl);
                    }
                }

                _context.Events.Remove(currentEvent);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Event '{currentEvent.Name}' was successfully deleted.";
            }

            return RedirectToAction(nameof(Index));
        }

        private bool EventExists(int id) =>
            _context.Events.Any(e => e.EventId == id);

        private string? ValidateImageFile(IFormFile imageFile)
        {
            if (imageFile.Length > 5 * 1024 * 1024)
                return "Image size cannot exceed 5MB.";

            var allowedContentTypes = new[] { "image/jpeg", "image/png", "image/webp", "image/gif" };
            if (!allowedContentTypes.Contains(imageFile.ContentType.ToLowerInvariant()))
                return "Only JPG, PNG, WEBP, and GIF images are allowed.";

            return null;
        }
    }
}