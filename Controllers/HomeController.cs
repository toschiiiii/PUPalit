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
        private const int PageSize = 2; //shows how many listing in one page
        private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int page = 1)
        {
            // Start a query, show available listing only and the category that they choose
            var query = _context.Listings
                .Include(l => l.Category) // for each listing (l), keep it if its status is Available
                .Where(l => l.Status == ListingStatus.Available) // .where keeps only those listings
                .OrderByDescending(l => l.PostedAt)
                .ThenByDescending(l => l.Id); 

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
