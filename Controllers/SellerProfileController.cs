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
    private const long MaxPhotoFileSize = 2 * 1024 * 1024;
    private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".webp" };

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

    // Validates the uploaded photo for allowed extensions and size
    private void ValidatePhoto(IFormFile? photo, string key) 
    {
        if (photo == null) return;

        var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
        if (!AllowedExtensions.Contains(ext) || photo.Length > MaxPhotoFileSize)
        {
            ModelState.AddModelError("key", $"Only JPG, PNG, or WEBP up to 2 MB.");
        }
    }

    // Saves the photo to wwwroot/uploads/shops and returns the file path
    private async Task<string> SavePhotoAsync(IFormFile photo)
    {
        var ext = Path.GetExtension(photo.FileName).ToLowerInvariant();
        var folder = Path.Combine(_env.WebRootPath, "uploads", "shops");
        Directory.CreateDirectory(folder);

        var fileName = $"{Guid.NewGuid():N}{ext}";
               
        await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
        {
            await photo.CopyToAsync(stream);
        }

        return $"/uploads/shops/{fileName}";
    }

    // Deletes the photo in wwwroot/uploads/shops
    private void DeletePhotoFile(string? filePath)
    {
        if (string.IsNullOrEmpty(filePath))
        {
            return;
        }

        var fullPath = Path.Combine(_env.WebRootPath, filePath.TrimStart('/'));
        if (System.IO.File.Exists(fullPath))    
        {
            System.IO.File.Delete(fullPath);
        }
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

        ValidatePhoto(viewModel.Photo, nameof(viewModel.Photo));

        if (!ModelState.IsValid)
        {
            viewModel.AvailableCategories = await _context.Categories.ToListAsync();
            return View(viewModel);
        }

        string? photoPath = null;
        if (viewModel.Photo is { Length: > 0 })
        {
            photoPath = await SavePhotoAsync(viewModel.Photo);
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

        ValidatePhoto(viewModel.Photo, nameof(viewModel.Photo));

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

        string? oldPhotoPath = null;
        if (viewModel.Photo is { Length: > 0})
        {
            oldPhotoPath = sellerProfile.PhotoPath;
            sellerProfile.PhotoPath = await SavePhotoAsync(viewModel.Photo);
        }

        sellerProfile.Categories.Clear();
        foreach (var category in selectedCategories)
        {
            sellerProfile.Categories.Add(category);
        }

        DeletePhotoFile(oldPhotoPath);

        await _context.SaveChangesAsync();
        return RedirectToAction("Index", "Profile", new
        {
            profileHandle = user.ProfileHandle
        }
        );
    }
}
