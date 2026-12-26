using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers;
public class SellerDirectoryController : Controller
{
    private readonly AppDbContext _context;
    public SellerDirectoryController(AppDbContext context)
    {
        _context = context;
    }

    // List all sellers, and filter by category and sellingToday status
    [HttpGet]
    public async Task<IActionResult> Index(List<int>? categoryIds, bool sellingToday, string? q)
    {
        var today = SellerProfile.PhilippineToday();
        var selectedIds = categoryIds ?? new List<int>();

        var query = _context.SellerProfiles.AsNoTracking().AsQueryable();

        if (selectedIds.Count > 0)
        {
            query = query.Where(s => s.Categories.Any(c => selectedIds.Contains(c.Id)));
        }

        if (sellingToday)
        {
            query = query.Where(s => s.SellingTodayDate == today);
        }

        // Search by shop name, description or category
        var search = q?.Trim();
        if (!string.IsNullOrEmpty(search))
        {
            query = query.Where(s => s.ShopName.Contains(search)
                || (s.Description != null && s.Description.Contains(search))
                || s.Categories.Any(c => c.Name.Contains(search)));
        }
        ViewData["Search"] = search;

        var profiles = await query
            .Include(s => s.Seller)
            .Include(s => s.Categories)
            .AsSplitQuery()
            .ToListAsync();

        var sellers = profiles.Select(s => new SellerDirectoryItemViewModel
        {
            ShopName = s.ShopName,
            PhotoPath = s.PhotoPath,
            SellerType = s.SellerType,
            ProfileHandle = s.Seller?.ProfileHandle ?? string.Empty,
            IsSellingToday = s.IsSellingToday,
            Categories = s.Categories.Select(c => c.Name).OrderBy(n => n).ToList()
        })
            .OrderByDescending(s => s.IsSellingToday)
            .ThenBy(s => s.ShopName)
            .ToList();

        var model = new SellerDirectoryViewModel
        {
            Sellers = sellers,
            Categories = await _context.Categories.AsNoTracking().OrderBy(c => c.Name).ToListAsync(),
            CategoryIds = selectedIds,
            SellingToday = sellingToday
        };

        return View(model);
    }
}
