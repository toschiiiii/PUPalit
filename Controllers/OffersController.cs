using System.Globalization;
using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    [Authorize]
    public class OffersController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public OffersController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        // The name of the logged-in user, so nobody can pretend to be someone else
        private async Task<string> CurrentNameAsync()
        {
            var me = await _userManager.GetUserAsync(User);
            var name = me?.FullName ?? "";
            return name.Length > 50 ? name[..50] : name;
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
            ViewData["ListingStatus"] = listing.Status;
            ViewData["SellerId"] = listing.SellerId;
            ViewData["CurrentName"] = await CurrentNameAsync();
            return View(await _context.Offers
                .Where(o => o.ListingId == listingId)
                .OrderByDescending(o => o.CreatedAt)
                .ToListAsync());
        }

        // POST: Offers/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Create([Bind("ListingId,Amount")] Offer offer)
        {
            var listing = await _context.Listings.FindAsync(offer.ListingId);
            if (listing == null)
            {
                return NotFound();
            }

            offer.BuyerName = await CurrentNameAsync();
            ModelState.Remove(nameof(Offer.BuyerName));

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter an offer above 0.";
                return RedirectToAction(nameof(Index), new { listingId = offer.ListingId });
            }

            offer.Amount = Math.Round(offer.Amount, 2);

            if (listing.Status != ListingStatus.Available)
            {
                TempData["Error"] = "This item is no longer open for offers.";
            }
            else if (offer.Amount > listing.Price)
            {
                TempData["Error"] = "Your offer cannot be higher than the asking price (" + Money(listing.Price) + ").";
            }
            else if (await _context.Offers.AnyAsync(o => o.ListingId == offer.ListingId
                && o.BuyerName == offer.BuyerName
                && (o.Status == OfferStatus.Pending || o.Status == OfferStatus.Countered)))
            {
                TempData["Error"] = "You already have an open offer on this item. Please wait for a reply.";
            }
            else
            {
                offer.Status = OfferStatus.Pending;
                offer.CreatedAt = DateTime.UtcNow;
                _context.Add(offer);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { listingId = offer.ListingId });
        }

        // POST: Offers/Respond/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Respond(int id, string decision, decimal? counterAmount)
        {
            var offer = await _context.Offers
                .Include(o => o.Listing)
                .FirstOrDefaultAsync(o => o.Id == id);
            if (offer == null)
            {
                return NotFound();
            }

            var listing = offer.Listing!;

            // Only the seller answers a new offer, and only the buyer answers a counter offer
            var isSeller = User.IsInRole("Admin") || listing.SellerId == User.FindFirstValue(ClaimTypes.NameIdentifier);
            var isBuyer = offer.BuyerName == await CurrentNameAsync();
            if (offer.Status == OfferStatus.Pending && !isSeller) return Forbid();
            if (offer.Status == OfferStatus.Countered && !isBuyer) return Forbid();

            string? error = null;

            if (offer.Status == OfferStatus.Pending)
            {
                // The seller answers a new offer
                if (decision == "accept")
                {
                    error = await AcceptAsync(offer);
                }
                else if (decision == "decline")
                {
                    offer.Status = OfferStatus.Declined;
                }
                else if (decision == "counter")
                {
                    var counter = counterAmount == null ? 0 : Math.Round(counterAmount.Value, 2);
                    if (counter <= offer.Amount || counter > listing.Price)
                    {
                        error = "A counter offer must be higher than the offer (" + Money(offer.Amount)
                            + ") and not higher than the asking price (" + Money(listing.Price) + ").";
                    }
                    else
                    {
                        offer.Status = OfferStatus.Countered;
                        offer.CounterAmount = counter;
                    }
                }
                else
                {
                    error = "Unknown action.";
                }
            }
            else if (offer.Status == OfferStatus.Countered)
            {
                // The buyer answers the seller's counter offer
                if (decision == "accept-counter")
                {
                    error = await AcceptAsync(offer);
                }
                else if (decision == "decline-counter")
                {
                    offer.Status = OfferStatus.Declined;
                }
                else
                {
                    error = "Unknown action.";
                }
            }
            else
            {
                error = "This offer is already closed.";
            }

            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index), new { listingId = offer.ListingId });
        }

        // Accept an offer: reserve the item and close the other open offers
        private async Task<string?> AcceptAsync(Offer offer)
        {
            var listing = offer.Listing!;
            if (listing.Status != ListingStatus.Available)
            {
                return "This item is no longer available.";
            }

            offer.Status = OfferStatus.Accepted;
            listing.Status = ListingStatus.Reserved;

            var others = await _context.Offers
                .Where(o => o.ListingId == offer.ListingId
                    && o.Id != offer.Id
                    && (o.Status == OfferStatus.Pending || o.Status == OfferStatus.Countered))
                .ToListAsync();
            foreach (var other in others)
            {
                other.Status = OfferStatus.Declined;
            }

            return null;
        }

        private static string Money(decimal value)
        {
            return value % 1 == 0
                ? value.ToString("0", CultureInfo.InvariantCulture)
                : value.ToString("0.00", CultureInfo.InvariantCulture);
        }
    }
}