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

        public async Task<IActionResult> Index(string? q, int? categoryId, ItemCondition? condition, decimal? minPrice, decimal? maxPrice, string? course, string? sort, int page = 1, string? tab = null, int take = 12)
        {
            // Old search links have a query string but no tab, so they go to Listings
            tab ??= Request.Query.Count > 0 ? "listings" : "all";
            if (tab != "listings")
                return View(await BuildFeedAsync(tab, Math.Clamp(take, 12, 120)));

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
                Tab = "listings",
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

        private async Task<HomeIndexViewModel> BuildFeedAsync(string tab, int take)
        {
            var now = DateTime.UtcNow;
            var model = new HomeIndexViewModel { Tab = tab, Take = take };
            var items = new List<FeedItem>();

            if (tab == "all")
            {
                var listings = await _context.Listings.Include(l => l.Photos)
                    .Where(l => l.Status == ListingStatus.Available && (l.ExpiresAt == null || l.ExpiresAt > now))
                    .OrderByDescending(l => l.PostedAt).Take(3).ToListAsync();
                items.AddRange(listings.Select(l => new FeedItem("For sale", l.Id, l.Title, l.Price,
                    l.PostedAt, l.Photos.OrderBy(p => p.Id).FirstOrDefault()?.FilePath)));
            }

            if (tab is "all" or "looking")
            {
                var posts = await _context.LookingForPosts
                    .Where(p => p.Status == LookingForStatus.Open && p.ExpiresAt > now)
                    .OrderByDescending(p => p.CreatedAt).Take(tab == "all" ? 2 : take + 1).ToListAsync();
                items.AddRange(posts.Select(p => new FeedItem("Looking for", p.Id, p.Title, p.Budget, p.CreatedAt, null)));
            }

            if (tab is "all" or "events")
            {
                model.Events = await _context.CampusEvents
                    .Where(e => e.StartsAt >= DateTime.Today)
                    .OrderBy(e => e.StartsAt).Take(tab == "all" ? 2 : 50).ToListAsync();
            }

            // The All tab is a short preview, so only Looking For has "Load more"
            model.HasMore = tab == "looking" && items.Count > take;
            var sorted = items.OrderByDescending(i => i.Date);
            model.Feed = tab == "all" ? sorted.ToList() : sorted.Take(take).ToList();
            return model;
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
