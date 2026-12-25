using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    [Authorize] 
    public class WishlistController : Controller
    {
        private readonly AppDbContext _context;

        public WishlistController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Wishlist 
        public async Task<IActionResult> Index()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            var items = await _context.WishlistItems
                .Where(w => w.UserId == userId)
                .Include(w => w.Listing!).ThenInclude(l => l.Category)
                .Include(w => w.Listing!).ThenInclude(l => l.Photos)
                .OrderByDescending(w => w.AddedAt) // most recently saved first
                .ToListAsync();

            return View(items);
        }

        // POST: Wishlist/Add 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Add(int listingId)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // The listing must exist
            if (!await _context.Listings.AnyAsync(l => l.Id == listingId))
            {
                return NotFound();
            }

            // Only add it if it's not saved yet
            var alreadySaved = await _context.WishlistItems
                .AnyAsync(w => w.UserId == userId && w.ListingId == listingId);
            if (!alreadySaved)
            {
                _context.WishlistItems.Add(new WishlistItem { UserId = userId, ListingId = listingId });
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Saved to your wishlist.";
            return RedirectToAction("Details", "Listings", new { id = listingId });
        }


        // POST: Wishlist/Remove
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Remove(int listingId, bool fromDetails = false) // changed
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier)!;

            // Find MY saved row for this listing
            var item = await _context.WishlistItems
                .FirstOrDefaultAsync(w => w.UserId == userId && w.ListingId == listingId);
            if (item != null)
            {
                _context.WishlistItems.Remove(item);
                await _context.SaveChangesAsync();
            }

            TempData["Message"] = "Removed from your wishlist.";

            // changed: stay on the listing if that's where the button was clicked
            if (fromDetails)
            {
                return RedirectToAction("Details", "Listings", new { id = listingId });
            }
            return RedirectToAction(nameof(Index));
        }
    }
}