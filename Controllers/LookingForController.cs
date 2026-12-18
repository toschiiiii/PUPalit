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

        public LookingForController(AppDbContext context)
        {
            _context = context;
        }

        // GET: LookingFor
        public async Task<IActionResult> Index()
        {
            var posts = await _context.LookingForPosts.ToListAsync();
            return View(posts
                .OrderBy(p => p.IsActive ? 0 : 1)
                .ThenByDescending(p => p.CreatedAt)
                .ToList());
        }

        // POST: LookingFor/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Create([Bind("PosterName,Title,Description,Budget")] LookingForPost post, DateTime? neededBy)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please enter your name and what you are looking for. The budget must be above 0.";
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

            post.PosterName = post.PosterName.Trim();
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
        [EnableRateLimiting("spam-guard")]
        public async Task<IActionResult> Close(int id, string decision)
        {
            var post = await _context.LookingForPosts.FindAsync(id);
            if (post == null)
            {
                return NotFound();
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
    }
}