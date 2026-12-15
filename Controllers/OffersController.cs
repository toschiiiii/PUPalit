using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class OffersController : Controller
    {
        private readonly AppDbContext _context;

        public OffersController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Offers?listingId=5
        public async Task<IActionResult> Index(int listingId)
        {
            var listing = await _context.Listings.FindAsync(listingId);
            if (listing == null)
            {
                return NotFound();
            }

            ViewData["ListingId"] = listingId;
            ViewData["ListingTitle"] = listing.Title;
            ViewData["ListingPrice"] = listing.Price;
            return View(await _context.Offers
                .Where(o => o.ListingId == listingId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync());
        }

        // POST: Offers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ListingId,BuyerName,Amount")] Offer offer)
        {
            var listing = await _context.Listings.FindAsync(offer.ListingId);
            if (listing == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                offer.Status = OfferStatus.Pending;
                offer.CreatedAt = DateTime.UtcNow;
                _context.Add(offer);
                await _context.SaveChangesAsync();
            }
            else
            {
                TempData["Error"] = "Please enter your name and an offer above 0.";
            }

            return RedirectToAction(nameof(Index), new { listingId = offer.ListingId });
        }

        // POST: Offers/Respond/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(int id, string decision, decimal? counterAmount)
        {
            var offer = await _context.Offers.FindAsync(id);
            if (offer == null)
            {
                return NotFound();
            }

            if (offer.Status == OfferStatus.Pending)
            {
                if (decision == "accept")
                {
                    offer.Status = OfferStatus.Accepted;
                }
                else if (decision == "decline")
                {
                    offer.Status = OfferStatus.Declined;
                }
                else if (decision == "counter" && counterAmount > 0 && counterAmount <= 100000)
                {
                    offer.Status = OfferStatus.Countered;
                    offer.CounterAmount = counterAmount;
                }
                else
                {
                    TempData["Error"] = "Please enter a counter offer above 0.";
                    return RedirectToAction(nameof(Index), new { listingId = offer.ListingId });
                }

                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { listingId = offer.ListingId });
        }
    }
}