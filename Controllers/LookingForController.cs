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

        // GET: LookingFor
        public async Task<IActionResult> Index()
        {
            var posts = await _context.LookingForPosts.ToListAsync();
            ViewData["CurrentName"] = await CurrentNameAsync();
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
    }
}