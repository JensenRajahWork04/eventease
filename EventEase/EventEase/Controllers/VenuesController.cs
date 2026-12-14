using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using Azure.Storage.Blobs;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace EventEase.Controllers
{
    public class VenuesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly BlobServiceClient _blobServiceClient;
        private readonly ILogger<VenuesController> _logger;
        private const string ContainerName = "venue-images";

        // Allowed image types and max size (5MB)
        private static readonly string[] AllowedContentTypes =
            { "image/jpeg", "image/png", "image/webp", "image/gif" };
        private const long MaxFileSizeBytes = 5 * 1024 * 1024;

        public VenuesController(
            ApplicationDbContext context,
            BlobServiceClient blobServiceClient,
            ILogger<VenuesController> logger)
        {
            _context = context;
            _blobServiceClient = blobServiceClient;
            _logger = logger;
        }


        // GET: Venues  (with optional search)

        public async Task<IActionResult> Index(string? searchString, string? availability)
        {
            ViewData["CurrentFilter"] = searchString;

            var venues = _context.Venues.AsQueryable();

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim().ToLower();
                venues = venues.Where(v =>
                    v.Name.ToLower().Contains(term) ||
                    v.Location.ToLower().Contains(term));
            }

            // Availability filter
            if (availability == "available")
                venues = venues.Where(v => v.IsAvailable);
            else if (availability == "unavailable")
                venues = venues.Where(v => !v.IsAvailable);

            return View(await venues.ToListAsync());
        }



        // GET: Venues/Details/5

        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();


            var venue = await _context.Venues
                .FirstOrDefaultAsync(m => m.VenueId == id);


            if (venue == null) return NotFound();

            return View(venue);
        }

       
        // GET: Venues/Create
      
        public IActionResult Create()
        {
            return View();
        }

        // POST: Venues/Create

        // POST: Venues/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Name,Location,Capacity,Description,IsAvailable")] Venue venue, IFormFile? imageFile)
        {
            // These tell the app to ignore the "missing" image requirements
            ModelState.Remove("imageFile");
            ModelState.Remove("ImageUrl");
            ModelState.Remove("Bookings");

            if (ModelState.IsValid)
            {
                // Check if a file was actually uploaded before trying to use Azurite
                if (imageFile != null && imageFile.Length > 0)
                {
                    var uploadResult = await UploadImageAsync(imageFile);
                    if (uploadResult.Url != null)
                    {
                        venue.ImageUrl = uploadResult.Url;
                    }
                }
                else
                {
                    // Use a placeholder link so the app doesn't break
                    venue.ImageUrl = "https://via.placeholder.com/150";
                }

                _context.Add(venue);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(venue);
        }


        // GET: Venues/Edit/5

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues.FindAsync(id);
            if (venue == null) return NotFound();

            return View(venue);
        }

        
        // POST: Venues/Edit/5
       
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(
            int id,
            [Bind("VenueId,Name,Location,Capacity,Description,ImageUrl,IsAvailable")] Venue venue,
            IFormFile? imageFile)
        {
            if (id != venue.VenueId) return NotFound();

            // Validate new image if one was supplied
            if (imageFile != null && imageFile.Length > 0)
            {
                var imageError = ValidateImageFile(imageFile);
                if (imageError != null)
                    ModelState.AddModelError("imageFile", imageError);
            }

            if (!ModelState.IsValid)
                return View(venue);

            try
            {
                if (imageFile != null && imageFile.Length > 0)
                {
                    // Delete the OLD blob so we don't leave orphans in Azurite
                    await DeleteBlobIfManagedAsync(venue.ImageUrl);

                    var uploadResult = await UploadImageAsync(imageFile);
                    if (uploadResult.Error != null)
                    {
                        ModelState.AddModelError("imageFile", uploadResult.Error);
                        return View(venue);
                    }
                    venue.ImageUrl = uploadResult.Url!;
                }
                // If no new image supplied, the hidden input retains the existing ImageUrl via model binding

                _context.Update(venue);
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = $"Venue '{venue.Name}' was updated successfully!";
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!VenueExists(venue.VenueId)) return NotFound();
                throw;
            }

            return RedirectToAction(nameof(Index));
        }

      
        // GET: Venues/Delete/5
  
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var venue = await _context.Venues
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(m => m.VenueId == id);

            if (venue == null) return NotFound();

            // Warn the view so it can disable the confirm button
            ViewBag.HasBookings = venue.Bookings != null && venue.Bookings.Any();

            return View(venue);
        }

        // POST: Venues/Delete/5
     
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var venue = await _context.Venues
                .Include(v => v.Bookings)
                .FirstOrDefaultAsync(m => m.VenueId == id);

            if (venue == null) return NotFound();

            if (venue.Bookings != null && venue.Bookings.Any())
            {
                TempData["ErrorMessage"] =
                    $"Cannot delete '{venue.Name}' — it has {venue.Bookings.Count} active booking(s). " +
                    "Please remove all associated bookings first.";
                return RedirectToAction(nameof(Index));
            }

            // Clean up blob so Azurite doesn't accumulate orphaned files
            await DeleteBlobIfManagedAsync(venue.ImageUrl);

            _context.Venues.Remove(venue);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Venue '{venue.Name}' was deleted successfully.";
            return RedirectToAction(nameof(Index));
        }

        
        // PRIVATE HELPERS
    

        private bool VenueExists(int id) =>
            _context.Venues.Any(e => e.VenueId == id);

     
        // Returns a validation error string, or null if the file is acceptable.
      
        private static string? ValidateImageFile(IFormFile file)
        {
            if (!AllowedContentTypes.Contains(file.ContentType.ToLower()))
                return "Only JPG, PNG, WEBP, or GIF images are allowed.";

            if (file.Length > MaxFileSizeBytes)
                return "Image must be smaller than 5 MB.";

            return null;
        }

    
        // Uploads an image to the venue-images Azurite container.
        // Returns the public URL on success, or an error message on failure.

        private async Task<(string? Url, string? Error)> UploadImageAsync(IFormFile file)
        {
            try
            {
                var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                // CreateIfNotExists is intentionally called here so it works on first run,
                // but in production this should be handled at startup.
                await containerClient.CreateIfNotExistsAsync(
                    Azure.Storage.Blobs.Models.PublicAccessType.Blob);

                var blobName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                var blobClient = containerClient.GetBlobClient(blobName);

                using var stream = file.OpenReadStream();
                await blobClient.UploadAsync(stream, overwrite: true);

                return (blobClient.Uri.ToString(), null);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Azurite upload failed for file {FileName}", file.FileName);
                return (null, "Image upload failed. Please ensure Azurite is running and try again.");
            }
        }


        // Deletes a blob only if the URL belongs to our managed container.
        // Skips safely if the URL is external (e.g. an old Unsplash placeholder).

        private async Task DeleteBlobIfManagedAsync(string? imageUrl)
        {
            if (string.IsNullOrEmpty(imageUrl) || !imageUrl.Contains(ContainerName))
                return;

            try
            {
                var uri = new Uri(imageUrl);
                var blobName = Path.GetFileName(uri.LocalPath);
                var containerClient = _blobServiceClient.GetBlobContainerClient(ContainerName);
                await containerClient.GetBlobClient(blobName).DeleteIfExistsAsync();
            }
            catch (Exception ex)
            {
                // Log but don't block the delete operation — orphaned blob is preferable to a stuck record
                _logger.LogWarning(ex, "Could not delete blob for URL {Url}", imageUrl);
            }
        }
    }
}