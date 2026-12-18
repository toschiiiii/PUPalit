using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers;

[Authorize(Roles = "Seller")]
public class SellerProfileController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IWebHostEnvironment _env;

    public SellerProfileController(
        AppDbContext context,
        UserManager<ApplicationUser> userManager,
        IWebHostEnvironment env)
    {
        _context = context;
        _userManager = userManager;
        _env = env;
    }

    private static SellerType GetSellerType(ApplicationUser user) =>
        user.UserType == UserType.Student ? SellerType.StudentLatag : SellerType.LocalBusiness;

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        // Redirect to profile page if seller profile already exists
        if (await _context.SellerProfiles.AnyAsync(s => s.SellerId == user.Id))
            return RedirectToAction("Index", "Profile", new
            {
                profileHandle = user.ProfileHandle
            }
            );

        // Prepare view model for creating a new seller profile
        var viewModel = new SellerProfileViewModel
        {
            SellerType = GetSellerType(user),
            AvailableCategories = await _context.Categories.ToListAsync(),
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(SellerProfileViewModel viewModel)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        if (viewModel.SelectedCategoryIds.Count == 0)
        {
            ModelState.AddModelError(nameof(viewModel.SelectedCategoryIds), "Please select at least one category.");
        }

        if (!ModelState.IsValid)
        {
            viewModel.AvailableCategories = await _context.Categories.ToListAsync();
            return View(viewModel);
        }
        
        // Fetch the selected categories from the form
        var selectedCategories = await _context.Categories
            .Where(c => viewModel.SelectedCategoryIds.Contains(c.Id))
            .ToListAsync();

        var sellerProfile = new SellerProfile
        {
            SellerId = user.Id,
            ShopName = viewModel.ShopName,
            Description = viewModel.Description,
            SellerType = GetSellerType(user),
            Categories = selectedCategories
        };

        _context.SellerProfiles.Add(sellerProfile);
        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Profile", new 
        { 
            profileHandle = user.ProfileHandle 
        }
        );
    }

    [HttpGet]
    public async Task<IActionResult> Edit()
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        // Users can only edit their seller profile if it exists
        var sellerProfile = await _context.SellerProfiles
            .AsNoTracking()
            .Include(s => s.Categories)
            .FirstOrDefaultAsync(s => s.SellerId == user.Id);

        if (sellerProfile == null)
            return RedirectToAction(nameof(Create));

        // Prepare view model for editing the existing seller profile
        var viewModel = new SellerProfileViewModel
        {
            ShopName = sellerProfile.ShopName,
            Description = sellerProfile.Description,
            SellerType = sellerProfile.SellerType,
            SelectedCategoryIds = sellerProfile.Categories.Select(c => c.Id).ToList(),
            AvailableCategories = await _context.Categories.ToListAsync(),
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(SellerProfileViewModel viewModel)
    {
        var user = await _userManager.GetUserAsync(User);
        if (user == null)
            return Challenge();

        var sellerProfile = await _context.SellerProfiles
            .Include(s => s.Categories)
            .FirstOrDefaultAsync(s => s.SellerId == user.Id);

        if (sellerProfile == null)
            return RedirectToAction(nameof(Create));

        if (viewModel.SelectedCategoryIds.Count == 0)
        {
            ModelState.AddModelError(nameof(viewModel.SelectedCategoryIds), "Please select at least one category.");
        }

        if (!ModelState.IsValid)
        {
            viewModel.AvailableCategories = await _context.Categories.ToListAsync();
            return View(viewModel);
        }

        var selectedCategories = await _context.Categories
            .Where(c => viewModel.SelectedCategoryIds.Contains(c.Id))
            .ToListAsync();

        // Update the seller profile with the new values
        sellerProfile.ShopName = viewModel.ShopName;
        sellerProfile.Description = viewModel.Description;
        
        sellerProfile.Categories.Clear();
        foreach (var category in selectedCategories)
        {
            sellerProfile.Categories.Add(category);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction("Index", "Profile", new
        {
            profileHandle = user.ProfileHandle
        }
        );
    }
}
