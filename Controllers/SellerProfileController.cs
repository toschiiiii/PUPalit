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
            SellerType = user.UserType == UserType.Student ? SellerType.StudentLatag : SellerType.LocalBusiness,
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

        string? photoPath = null;

        if (viewModel.Photo is { Length: > 0 })
        {
            var ext = Path.GetExtension(viewModel.Photo.FileName).ToLowerInvariant();
            string[] allowed = [".jpg", ".jpeg", ".png", ".webp"];
            if (!allowed.Contains(ext) || viewModel.Photo.Length > 2 * 1024 * 1024)
            {
                ModelState.AddModelError(nameof(viewModel.Photo), "Only JPG, PNG, or WEBP up to 2 MB.");
                return View(viewModel);
            }

            // Save the uploaded photo to wwwroot/uploads/shops
            var folder = Path.Combine(_env.WebRootPath, "uploads", "shops");
            Directory.CreateDirectory(folder);
            var fileName = $"{Guid.NewGuid():N}{ext}";  
            await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
            {
                await viewModel.Photo.CopyToAsync(stream);
            }

            photoPath = $"/uploads/shops/{fileName}";
        }
        
        // Fetch the selected categories from the form
        var selectedCategories = await _context.Categories
            .Where(c => viewModel.SelectedCategoryIds.Contains(c.Id))
            .ToListAsync();

        var sellerProfile = new SellerProfile
        {
            SellerId = user.Id,
            ShopName = viewModel.ShopName,
            PhotoPath = photoPath,
            Description = viewModel.Description,
            SellerType = viewModel.SellerType,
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
}
