using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class MessagesController : Controller
    {
        private readonly AppDbContext _context;

        public MessagesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Messages?listingId=5
        public async Task<IActionResult> Index(int listingId)
        {
            var listing = await _context.Listings.FindAsync(listingId);
            if (listing == null)
            {
                return NotFound();
            }

            ViewData["ListingId"] = listingId;
            ViewData["ListingTitle"] = listing.Title;
            return View(await _context.Messages
                .Where(m => m.ListingId == listingId)
                .OrderBy(m => m.SentAt)
                .ToListAsync());
        }

        // POST: Messages/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("ListingId,SenderName,Body")] Message message)
        {
            var listing = await _context.Listings.FindAsync(message.ListingId);
            if (listing == null)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                message.SentAt = DateTime.UtcNow;
                _context.Add(message);
                await _context.SaveChangesAsync();
            }
            else
            {
                TempData["Error"] = "Please enter your name and a message.";
            }

            return RedirectToAction(nameof(Index), new { listingId = message.ListingId });
        }
    }
}