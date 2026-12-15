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

        // GET: Reports/Create?listingId=5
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