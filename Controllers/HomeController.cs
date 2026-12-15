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

        public async Task<IActionResult> Index()
        {
            // Start a query, show available listing only and the category that they choose
            var query = _context.Listings
                .Include(l => l.Category) // for each listing (l), keep it if its status is Available
                .Where(l => l.Status == ListingStatus.Available); // .where keeps only those listings

            // Run, newest first
            var listings = await query
                .OrderByDescending(l => l.PostedAt)
                .ToListAsync();

            //Put the result in ViewModel box and send it to the page
            var model = new HomeIndexViewModel
            {
                Listings = listings,
                TotalCount = listings.Count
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
