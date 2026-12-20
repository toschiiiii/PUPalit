using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    [Authorize]
    public class MessagesController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public MessagesController(AppDbContext context, UserManager<ApplicationUser> userManager)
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
        public async Task<IActionResult> Create([Bind("ListingId,Body")] Message message)
        {
            var listing = await _context.Listings.FindAsync(message.ListingId);
            if (listing == null)
            {
                return NotFound();
            }

            message.SenderName = await CurrentNameAsync();
            ModelState.Remove(nameof(Message.SenderName));

            if (ModelState.IsValid)
            {
                message.SentAt = DateTime.UtcNow;
                _context.Add(message);
                await _context.SaveChangesAsync();
            }
            else
            {
                TempData["Error"] = "Please enter a message.";
            }

            return RedirectToAction(nameof(Index), new { listingId = message.ListingId });
        }
    }
}