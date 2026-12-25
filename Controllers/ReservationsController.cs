using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    [Authorize]
    public class ReservationsController : Controller
    {
        private readonly AppDbContext _context;

        public ReservationsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reservations/Mine
        // The reservations the logged-in user made as a buyer
        public async Task<IActionResult> Mine()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var items = await _context.Reservations
                .Where(r => r.BuyerId == userId)
                .Include(r => r.Listing).ThenInclude(l => l!.MeetupLocation)
                .Include(r => r.Listing).ThenInclude(l => l!.Category)
                .Include(r => r.Listing).ThenInclude(l => l!.Photos)
                .OrderByDescending(r => r.RequestedAt)
                .ToListAsync();

            return View(items);
        }

        // GET: Reservations
        // The reservations on the logged-in seller's listings
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var items = await _context.Reservations
                .Where(r => r.Listing!.SellerId == userId)
                .Include(r => r.Listing)
                .Include(r => r.Buyer)
                .OrderBy(r => r.Status) // Pending first
                .ThenByDescending(r => r.RequestedAt)
                .ToListAsync();

            return View(items);
        }

        // POST: Reservations/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(int listingId, string? note)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var listing = await _context.Listings.FindAsync(listingId);
            if (listing == null)
            {
                return NotFound();
            }

            var cleanNote = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            if (cleanNote != null && cleanNote.Length > 200)
            {
                cleanNote = cleanNote[..200];
            }

            if (listing.SellerId == null || listing.SellerId == userId)
            {
                TempData["Error"] = "You cannot reserve this listing.";
            }
            else if (listing.Status != ListingStatus.Available)
            {
                TempData["Error"] = "This item is no longer available.";
            }
            else if (listing.ExpiresAt != null && listing.ExpiresAt <= DateTime.UtcNow)
            {
                TempData["Error"] = "This item is no longer available.";
            }
            else if (await _context.Reservations.AnyAsync(r => r.ListingId == listingId
                && r.BuyerId == userId
                && r.Status == ReservationStatus.Pending))
            {
                TempData["Error"] = "You already have a pending reservation for this item.";
            }
            else
            {
                _context.Reservations.Add(new Reservation
                {
                    ListingId = listingId,
                    BuyerId = userId,
                    Note = cleanNote
                });
                await _context.SaveChangesAsync();
                TempData["Message"] = "Reservation sent. The seller will confirm or decline it.";
            }

            return RedirectToAction("Details", "Listings", new { id = listingId });
        }

        // POST: Reservations/Respond
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Respond(int id, string decision)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var reservation = await _context.Reservations
                .Include(r => r.Listing)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (reservation == null)
            {
                return NotFound();
            }

            // Only the seller of the listing can answer
            if (reservation.Listing!.SellerId != userId)
            {
                return Forbid();
            }

            if (reservation.Status != ReservationStatus.Pending)
            {
                TempData["Error"] = "This reservation is already answered.";
            }
            else if (decision == "confirm")
            {
                if (reservation.Listing.Status != ListingStatus.Available
                || (reservation.Listing.ExpiresAt != null && reservation.Listing.ExpiresAt <= DateTime.UtcNow))
                {
                    TempData["Error"] = "This item is no longer available.";
                }
                else
                {
                    reservation.Status = ReservationStatus.Confirmed;
                    reservation.Listing.Status = ListingStatus.Reserved;

                    // The other pending requests for this item are declined
                    var others = await _context.Reservations
                        .Where(r => r.ListingId == reservation.ListingId
                            && r.Id != reservation.Id
                            && r.Status == ReservationStatus.Pending)
                        .ToListAsync();
                    foreach (var other in others)
                    {
                        other.Status = ReservationStatus.Declined;
                    }

                    await _context.SaveChangesAsync();
                    TempData["Message"] = "Reservation confirmed. The item is now reserved.";
                }
            }
            else if (decision == "decline")
            {
                reservation.Status = ReservationStatus.Declined;
                await _context.SaveChangesAsync();
                TempData["Message"] = "Reservation declined.";
            }
            else
            {
                TempData["Error"] = "Unknown action.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}