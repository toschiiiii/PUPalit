using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.RateLimiting;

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
        private string Me => User.FindFirstValue(ClaimTypes.NameIdentifier)!;

        // Opens the listing with the chat box showing
        public IActionResult Index(int listingId) =>
            RedirectToAction("Details", "Listings", new { id = listingId, chat = true });

        public async Task<IActionResult> Thread(int listingId, string? buyerId)
        {
            var listing = await _context.Listings.Include(l => l.Seller)
                .FirstOrDefaultAsync(l => l.Id == listingId);
            if (listing == null) return NotFound();

            var isSeller = listing.SellerId == Me;
            if (!isSeller) buyerId = Me; // buyers only ever see their own chat

            if (isSeller && buyerId == null)
            {
                var ids = _context.Messages.Where(m => m.ListingId == listingId).Select(m => m.BuyerId);
                var buyers = await _context.Users.Where(u => ids.Contains(u.Id))
                    .Select(u => new { id = u.Id, name = u.FullName }).ToListAsync();
                return Json(new { title = listing.Title, buyers });
            }

            var rows = await _context.Messages
                .Where(m => m.ListingId == listingId && m.BuyerId == buyerId)
                .OrderBy(m => m.SentAt).ToListAsync();

            var other = isSeller
                ? (await _userManager.FindByIdAsync(buyerId!))?.FullName
                : listing.Seller?.FullName;

            return Json(new
            {
                title = listing.Title,
                name = other ?? "Unknown",
                buyerId,
                isSeller,
                messages = rows.Select(m => new
                {
                    body = m.Body,
                    mine = m.SenderId == Me,
                    sentAt = DateTime.SpecifyKind(m.SentAt, DateTimeKind.Utc)
                })
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Send(int listingId, string? buyerId, string? body)
        {
            var listing = await _context.Listings.FindAsync(listingId);
            if (listing == null) return NotFound();

            body = body?.Trim();
            if (string.IsNullOrEmpty(body) || body.Length > 500) return BadRequest();

            if (listing.SellerId != Me) buyerId = Me;
            // A seller can only reply to someone who already wrote
            else if (!await _context.Messages.AnyAsync(m => m.ListingId == listingId && m.BuyerId == buyerId))
                return Forbid();

            _context.Messages.Add(new Message
            {
                ListingId = listingId,
                BuyerId = buyerId,
                SenderId = Me,
                SenderName = await CurrentNameAsync(),
                Body = body,
                SentAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();
            return Ok();
        }
    }
}