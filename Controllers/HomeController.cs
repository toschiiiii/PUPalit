using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class HomeController : Controller
    {
        private const int PageSize = 12; //shows how many listing in one page
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(string? q, int? categoryId, ItemCondition? condition, decimal? minPrice, decimal? maxPrice, string? course, string? sort, int page = 1)
        {
            // Start a query, show available listing only and the category that they choose
            var query = _context.Listings
                .Include(l => l.Category) // for each listing (l), keep it if its status is Available
                .Include(l => l.Photos) // also load each listing's photos, for the card picture
                .Where(l => l.Status == ListingStatus.Available); // .where keeps only those listings 

            // Hide archived listings
            var now = DateTime.UtcNow;
            query = query.Where(l => l.ExpiresAt == null || l.ExpiresAt > now);

            // Keyword search in title and description (FR-SBM-2)
            if (!string.IsNullOrWhiteSpace(q)) //If the box is empty, we skip the search and show everything
            {
                var keyword = q.Trim(); //remove extra spaces
                query = query.Where(l => l.Title.Contains(keyword)
                    || (l.Description != null && l.Description.Contains(keyword)));
            }

            // Filters (FR-SBM-3)
            if (categoryId.HasValue)
                query = query.Where(l => l.CategoryId == categoryId.Value);
            if (condition.HasValue)
                query = query.Where(l => l.Condition == condition.Value);
            if (minPrice.HasValue)
                query = query.Where(l => l.Price >= minPrice.Value);
            if (maxPrice.HasValue)
                query = query.Where(l => l.Price <= maxPrice.Value);
            if (!string.IsNullOrWhiteSpace(course))
            {
                var courseText = course.Trim();
                query = query.Where(l => l.CourseSubject != null && l.CourseSubject.Contains(courseText));
            }

            // Sorting (FR-SBM-4). Id is a tie-breaker so pages stay stable.
            sort ??= "newest";
            query = sort switch
            {
                "oldest" => query.OrderBy(l => l.PostedAt).ThenBy(l => l.Id),
                "price_asc" => query.OrderBy(l => l.Price).ThenByDescending(l => l.Id),
                "price_desc" => query.OrderByDescending(l => l.Price).ThenByDescending(l => l.Id),
                _ => query.OrderByDescending(l => l.PostedAt).ThenByDescending(l => l.Id),
            };


            // Count all matches, then divide that in even pages
            var totalCount = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)PageSize));

            // keep the pg no. between 1 and last page
            page = Math.Clamp(page, 1, totalPages);

            // Load only this page's listings
            var listings = await query
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync(); 

            //Put the result in ViewModel box and send it to the page
            var model = new HomeIndexViewModel
            {
                Q = q,
                CategoryId = categoryId,
                Condition = condition,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Course = course,
                Sort = sort,
                Categories = new SelectList(
                    await _context.Categories.OrderBy(c => c.Name == "Other").ThenBy(c => c.Name).ToListAsync(),
                    "Id", "Name", categoryId),
                Listings = listings,
                TotalCount = totalCount,
                Page = page,
                TotalPages = totalPages
            };

            return View(model);
        }



        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
