using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EventEase.Data;
using EventEase.Models;
using Microsoft.Extensions.Logging;

namespace EventEase.Controllers
{
    public class BookingsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<BookingsController> _logger;

        // PHASE 3 SCAFFOLDING: We will inject Azure Event Grid and Cognitive Search clients here later.
        // private readonly EventGridPublisherClient _eventGridClient;
        // private readonly SearchClient _searchClient;

        public BookingsController(ApplicationDbContext context, ILogger<BookingsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        // GET: Bookings
        // UPDATED: Added status + eventTypeId + date range filters
        public async Task<IActionResult> Index(string? searchString, string? status, int? eventTypeId, DateTime? dateFrom, DateTime? dateTo)
        {
            // PHASE 3 SCAFFOLDING: Cognitive Search Stub
            /* if (!string.IsNullOrEmpty(searchString)) {
                   var results = await _searchClient.SearchAsync<Booking>(searchString);
                   return View(results.Value);
               }
            */

            // Pass EventTypes to view for the filter dropdown
            ViewBag.EventTypes = new SelectList(_context.EventTypes, "EventTypeId", "Name", eventTypeId);

            var bookings = _context.Bookings
                .Include(b => b.Event)
                    .ThenInclude(e => e.EventType)  // Loads EventType so badge shows in ledger
                .Include(b => b.Venue)
                .AsQueryable();

            // Search filter
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                var term = searchString.Trim().ToLower();
                bookings = bookings.Where(b =>
                    b.BookingId.ToString().Contains(term) ||
                    (b.Event != null && b.Event.Name.ToLower().Contains(term)) ||
                    b.CustomerName.ToLower().Contains(term));
            }

            // Status filter
            if (!string.IsNullOrWhiteSpace(status))
                bookings = bookings.Where(b => b.Status == status);

            // EventType filter
            if (eventTypeId.HasValue)
                bookings = bookings.Where(b => b.Event != null && b.Event.EventTypeId == eventTypeId.Value);

            // Date range filter — filters by BookingDate (the date the booking was made)
            // dateFrom: show bookings on or after this date
            // dateTo:   show bookings on or before this date (end of that day)
            if (dateFrom.HasValue)
                bookings = bookings.Where(b => b.BookingDate >= dateFrom.Value.Date);

            if (dateTo.HasValue)
                bookings = bookings.Where(b => b.BookingDate < dateTo.Value.Date.AddDays(1));

            return View(await bookings.ToListAsync());
        }

        // GET: Bookings/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // GET: Bookings/Create
        public IActionResult Create()
        {
            PopulateDropdowns();
            return View();
        }

        // POST: Bookings/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("BookingId,VenueId,EventId,CustomerName,CustomerEmail,CustomerPhone,Status")] Booking booking)
        {
            if (ModelState.IsValid)
            {
                var selectedEvent = await _context.Events.FindAsync(booking.EventId);

                if (selectedEvent == null)
                {
                    ModelState.AddModelError("EventId", "The selected event could not be found in the database.");
                    PopulateDropdowns(booking.VenueId, booking.EventId);
                    return View(booking);
                }

                if (selectedEvent.StartDate < DateTime.UtcNow)
                {
                    ModelState.AddModelError("EventId", "You cannot create a booking for an event that has already started or passed.");
                    PopulateDropdowns(booking.VenueId, booking.EventId);
                    return View(booking);
                }

                bool isDoubleBooked = await IsVenueDoubleBooked(booking.VenueId, booking.EventId);

                if (isDoubleBooked)
                {
                    _logger.LogWarning("Double booking prevented for VenueId {VenueId}", booking.VenueId);
                    ModelState.AddModelError(string.Empty, "Booking Failed: This venue is already booked for another event during these dates. Please select a different venue.");
                    PopulateDropdowns(booking.VenueId, booking.EventId);
                    return View(booking);
                }

                booking.BookingDate = DateTime.UtcNow;
                _context.Add(booking);
                await _context.SaveChangesAsync();

                // PHASE 3 SCAFFOLDING: Trigger Event Grid Notification
                /*
                 * TODO for Phase 3: Send event to Azure Event Grid to trigger Logic App (Email Confirmation)
                 * var myEvent = new EventGridEvent("EventEase.BookingCreated", "Booking", "1.0", booking);
                 * await _eventGridClient.SendEventAsync(myEvent);
                 */

                TempData["SuccessMessage"] = $"Success! Booking confirmed for {booking.CustomerName}.";
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(booking.VenueId, booking.EventId);
            return View(booking);
        }

        /*
        * Code Contribution : I added this logic to specifically stop users from double-booking a venue 
        * for the same dates, which was a core requirement for the error handling and 
        * validation section of the CLDV6211/w POE (Part 2).
        *
        * In-text Citation: (The Independent Institute of Education, 2026, p.9)
        *
        * Reference:
        * The Independent Institute of Education (IIE), 2026. Portfolio of Evidence: 
        * Cloud Development A [CLDV6211]. The Independent Institute of Education: Unpublished.
        */

        // GET: Bookings/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings.FindAsync(id);
            if (booking == null) return NotFound();

            PopulateDropdowns(booking.VenueId, booking.EventId, booking.VenueId);
            return View(booking);
        }

        // POST: Bookings/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("BookingId,VenueId,EventId,CustomerName,CustomerEmail,CustomerPhone,BookingDate,Status")] Booking booking)
        {
            if (id != booking.BookingId) return NotFound();

            if (ModelState.IsValid)
            {
                var selectedEvent = await _context.Events.FindAsync(booking.EventId);

                if (selectedEvent == null)
                {
                    ModelState.AddModelError("EventId", "The selected event could not be found.");
                    PopulateDropdowns(booking.VenueId, booking.EventId, booking.VenueId);
                    return View(booking);
                }

                if (selectedEvent.StartDate < DateTime.UtcNow)
                {
                    ModelState.AddModelError("EventId", "You cannot edit a booking to point to an event that has already started or passed.");
                    PopulateDropdowns(booking.VenueId, booking.EventId, booking.VenueId);
                    return View(booking);
                }

                bool isDoubleBooked = await IsVenueDoubleBooked(booking.VenueId, booking.EventId, booking.BookingId);

                if (isDoubleBooked)
                {
                    ModelState.AddModelError(string.Empty, "Update Failed: This venue is already booked for overlapping dates by another event.");
                    PopulateDropdowns(booking.VenueId, booking.EventId, booking.VenueId);
                    return View(booking);
                }

                try
                {
                    _context.Update(booking);
                    await _context.SaveChangesAsync();
                    TempData["SuccessMessage"] = "Booking updated successfully.";
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!BookingExists(booking.BookingId)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }

            PopulateDropdowns(booking.VenueId, booking.EventId, booking.VenueId);
            return View(booking);
        }

        // GET: Bookings/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var booking = await _context.Bookings
                .Include(b => b.Event)
                .Include(b => b.Venue)
                .FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking == null) return NotFound();

            return View(booking);
        }

        // POST: Bookings/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var booking = await _context.Bookings.FirstOrDefaultAsync(m => m.BookingId == id);

            if (booking != null)
            {
                string customerName = booking.CustomerName;
                _context.Bookings.Remove(booking);
                await _context.SaveChangesAsync();

                // PHASE 3 SCAFFOLDING
                /*
                 * TODO for Phase 3: Drop a message in Azure Queue Storage to process refunds
                 * await _queueClient.SendMessageAsync($"Cancel Booking ID: {id}");
                 */

                TempData["SuccessMessage"] = $"Booking for {customerName} successfully canceled.";
            }

            return RedirectToAction(nameof(Index));
        }

        // PRIVATE HELPERS

        private bool BookingExists(int id) => _context.Bookings.Any(e => e.BookingId == id);

        private void PopulateDropdowns(int? selectedVenueId = null, int? selectedEventId = null, int? includeVenueId = null)
        {
            var venuesQuery = _context.Venues.AsQueryable();
            if (includeVenueId.HasValue)
            {
                venuesQuery = venuesQuery.Where(v => v.IsAvailable || v.VenueId == includeVenueId.Value);
            }
            else
            {
                venuesQuery = venuesQuery.Where(v => v.IsAvailable);
            }

            // UI UPGRADE: Add the Start and End dates directly to the dropdown text!
            var eventsQuery = _context.Events.Select(e => new {
                EventId = e.EventId,
                DisplayTitle = e.Name + " (" + e.StartDate.ToString("dd MMM HH:mm") + " to " + e.EndDate.ToString("dd MMM HH:mm") + ")"
            });

            ViewData["VenueId"] = new SelectList(venuesQuery, "VenueId", "Name", selectedVenueId);
            ViewData["EventId"] = new SelectList(eventsQuery, "EventId", "DisplayTitle", selectedEventId);
        }

        // FIX: Replaced in-memory ToListAsync check with highly optimized SQL AnyAsync check
        private async Task<bool> IsVenueDoubleBooked(int venueId, int eventId, int? currentBookingId = null)
        {
            var targetEvent = await _context.Events.FindAsync(eventId);
            if (targetEvent == null) return false;

            return await _context.Bookings
                .Include(b => b.Event)
                .Where(b => b.VenueId == venueId)
                .Where(b => !currentBookingId.HasValue || b.BookingId != currentBookingId.Value)
                .AnyAsync(b => b.Event != null &&
                               b.Event.StartDate < targetEvent.EndDate &&
                               b.Event.EndDate > targetEvent.StartDate);
        }
    }
}