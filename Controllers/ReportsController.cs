using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class ReportsController : Controller
    {
        private readonly AppDbContext _context;

        public ReportsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Reports
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Index()
        {
            return View(await _context.Reports
                .Include(r => r.Listing!).ThenInclude(l => l.Photos)
                .Include(r => r.Listing!).ThenInclude(l => l.Category)
                .Include(r => r.Listing!).ThenInclude(l => l.Seller)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync());
        }

        // POST: Reports/Dismiss/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Dismiss(int id)
        {
            var report = await _context.Reports.FindAsync(id);
            if (report != null)
            {
                _context.Reports.Remove(report);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // POST: Reports/RemoveListing/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RemoveListing(int listingId)
        {
            var listing = await _context.Listings.FindAsync(listingId);
            if (listing != null)
            {
                _context.Listings.Remove(listing);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: Reports/Create?listingId=5
        [Authorize]
        public async Task<IActionResult> Create(int listingId)
        {
            var listing = await _context.Listings.FindAsync(listingId);
            if (listing == null)
            {
                return NotFound();
            }

            ViewData["ListingTitle"] = listing.Title;
            return View(new Report { ListingId = listingId });
        }

        // POST: Reports/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        public async Task<IActionResult> Create([Bind("ListingId,Reason")] Report report)
        {
            var listing = await _context.Listings.FindAsync(report.ListingId);
            if (listing == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                report.CreatedAt = DateTime.UtcNow;
                _context.Add(report);
                await _context.SaveChangesAsync();
                TempData["Message"] = "Thank you. Your report was sent.";
                return RedirectToAction("Details", "Listings", new { id = report.ListingId });
            }

            ViewData["ListingTitle"] = listing.Title;
            return View(report);
        }
    }
}