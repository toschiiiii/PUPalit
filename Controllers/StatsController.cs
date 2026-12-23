using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class StatsController : Controller
    {
        private readonly AppDbContext _context;

        public StatsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: Stats
        public async Task<IActionResult> Index()
        {
            var model = new StatsViewModel
            {
                TotalUsers = await _context.Users.CountAsync(),
                ActiveListings = await _context.Listings.CountAsync(l => l.Status == ListingStatus.Available),
                ItemsSold = await _context.Listings.CountAsync(l => l.Status == ListingStatus.Sold),
                TopCategories = await _context.Categories
                    .Select(c => new CategoryCount
                    {
                        Name = c.Name,
                        Count = _context.Listings.Count(l => l.CategoryId == c.Id)
                    })
                    .Where(c => c.Count > 0)
                    .OrderByDescending(c => c.Count)
                    .Take(5)
                    .ToListAsync()
            };

            return View(model);
        }
    }
}