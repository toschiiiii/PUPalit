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
    public class LookingForController : Controller
    {
        private const int DefaultDays = 14;
        private const int MaxDays = 30;

        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public LookingForController(AppDbContext context, UserManager<ApplicationUser> userManager)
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

        // True only for the person who posted the request
        private bool IsPoster(LookingForPost post)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return post.PosterId != null && post.PosterId == userId;
        }

        // GET: LookingFor
        public async Task<IActionResult> Index()
        {
            var posts = await _context.LookingForPosts.ToListAsync();
            ViewData["CurrentName"] = await CurrentNameAsync();
            ViewData["CurrentUserId"] = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ViewData["ResponseCounts"] = await _context.LookingForResponses
                .GroupBy(r => r.LookingForPostId)
                .Select(g => new { g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.Key, x => x.Count);
            return View(posts
                .OrderBy(p => p.IsActive ? 0 : 1)
                .ThenByDescending(p => p.CreatedAt)
                .ToList());
        }

        // POST: LookingFor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Create([Bind("Title,Description,Budget")] LookingForPost post, DateTime? neededBy)
        {
            post.PosterName = await CurrentNameAsync();
            post.PosterId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            ModelState.Remove(nameof(LookingForPost.PosterName));

            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter what you are looking for. The budget must be above 0.";
                return RedirectToAction(nameof(Index));
            }

            DateTime expiresAt;
            if (neededBy == null)
            {
                expiresAt = DateTime.UtcNow.AddDays(DefaultDays);
            }
            else if (neededBy.Value.Date < DateTime.Today || neededBy.Value.Date > DateTime.Today.AddDays(MaxDays))
            {
                TempData["Error"] = "The needed-by date must be from today up to " + MaxDays + " days from now.";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                expiresAt = neededBy.Value.Date.AddDays(1).AddSeconds(-1).ToUniversalTime();
            }

            post.Title = post.Title.Trim();
            if (post.Budget != null)
            {
                post.Budget = Math.Round(post.Budget.Value, 2);
            }

            var now = DateTime.UtcNow;
            if (await _context.LookingForPosts.CountAsync(p => p.PosterName == post.PosterName
                && p.Status == LookingForStatus.Open
                && p.ExpiresAt >= now) >= 3)
            {
                TempData["Error"] = "You can only have 3 open requests at a time. Mark one as found or cancel it first.";
                return RedirectToAction(nameof(Index));
            }

            post.Status = LookingForStatus.Open;
            post.CreatedAt = now;
            post.ExpiresAt = expiresAt;
            _context.Add(post);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // POST: LookingFor/Close/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Close(int id, string decision)
        {
            var post = await _context.LookingForPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            // Only the person who posted it (or an admin) can close it
            if (post.PosterName != await CurrentNameAsync() && !User.IsInRole("Admin"))
            {
                return Forbid();
            }

            if (!post.IsActive)
            {
                TempData["Error"] = "This request is already closed.";
            }
            else if (decision == "found")
            {
                post.Status = LookingForStatus.Found;
                await _context.SaveChangesAsync();
            }
            else if (decision == "cancel")
            {
                post.Status = LookingForStatus.Cancelled;
                await _context.SaveChangesAsync();
            }
            else
            {
                TempData["Error"] = "Unknown action.";
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: LookingFor/Respond/5  (a seller picks one of their listings)
        [Authorize(Roles = "Seller,Admin")]
        public async Task<IActionResult> Respond(int id)
        {
            var post = await _context.LookingForPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (post.PosterId == null || post.PosterId == userId || !post.IsActive)
            {
                TempData["Error"] = "You cannot respond to this request.";
                return RedirectToAction(nameof(Index));
            }

            ViewData["PostId"] = id;
            ViewData["PostTitle"] = post.Title;
            var listings = await _context.Listings
                .Where(l => l.SellerId == userId && l.Status == ListingStatus.Available)
                .OrderBy(l => l.Title)
                .ToListAsync();
            return View(listings);
        }

        // POST: LookingFor/Respond/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Seller,Admin")]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Respond(int id, int listingId, string? note)
        {
            var post = await _context.LookingForPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (post.PosterId == null || post.PosterId == userId || !post.IsActive)
            {
                TempData["Error"] = "You cannot respond to this request.";
                return RedirectToAction(nameof(Index));
            }

            // The listing must be yours and still available
            var listing = await _context.Listings
                .FirstOrDefaultAsync(l => l.Id == listingId && l.SellerId == userId && l.Status == ListingStatus.Available);
            if (listing == null)
            {
                TempData["Error"] = "Please pick one of your available listings.";
                return RedirectToAction(nameof(Respond), new { id });
            }

            if (await _context.LookingForResponses.AnyAsync(r => r.LookingForPostId == id && r.ListingId == listingId))
            {
                TempData["Error"] = "You already sent this listing for this request.";
                return RedirectToAction(nameof(Respond), new { id });
            }

            note = string.IsNullOrWhiteSpace(note) ? null : note.Trim();
            if (note != null && note.Length > 200)
            {
                note = note[..200];
            }

            _context.Add(new LookingForResponse
            {
                LookingForPostId = id,
                ListingId = listingId,
                Note = note,
                Status = ResponseStatus.Pending,
                CreatedAt = DateTime.UtcNow
            });
            await _context.SaveChangesAsync();

            TempData["Success"] = "Your listing was sent to the person who posted this request.";
            return RedirectToAction(nameof(Index));
        }

        // GET: LookingFor/Responses/5  (private: only the person who posted the request)
        [Authorize]
        public async Task<IActionResult> Responses(int id)
        {
            var post = await _context.LookingForPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
            }

            if (!IsPoster(post))
            {
                return Forbid();
            }

            ViewData["PostId"] = id;
            ViewData["PostTitle"] = post.Title;
            var responses = await _context.LookingForResponses
                .Include(r => r.Listing).ThenInclude(l => l!.Seller)
                .Where(r => r.LookingForPostId == id)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();
            return View(responses);
        }

        // POST: LookingFor/Decide/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Decide(int id, string decision)
        {
            var response = await _context.LookingForResponses
                .Include(r => r.LookingForPost)
                .FirstOrDefaultAsync(r => r.Id == id);
            if (response == null || response.LookingForPost == null)
            {
                return NotFound();
            }

            if (!IsPoster(response.LookingForPost))
            {
                return Forbid();
            }

            if (response.Status != ResponseStatus.Pending)
            {
                TempData["Error"] = "You already answered this response.";
            }
            else if (decision == "accept")
            {
                response.Status = ResponseStatus.Accepted;
                await _context.SaveChangesAsync();
            }
            else if (decision == "decline")
            {
                response.Status = ResponseStatus.Declined;
                await _context.SaveChangesAsync();
            }
            else
            {
                TempData["Error"] = "Unknown action.";
            }

            return RedirectToAction(nameof(Responses), new { id = response.LookingForPostId });
        }
    }
}