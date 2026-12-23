using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        public ProfileController(AppDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        [HttpGet("/Profile/{profileHandle}")]
        public async Task<IActionResult> Index(string? profileHandle)
        {
            if (string.IsNullOrEmpty(profileHandle))
            {
                return NotFound();
            }
            
            var user = await _context.Users
                .AsNoTracking()
                .Include(u => u.SellerProfile)
                    .ThenInclude(s => s!.Categories)
                .Include(u => u.SellerProfile)
                    .ThenInclude(s => s!.Schedules)
                        .ThenInclude(z => z!.LagoonZone)
                .AsSplitQuery()
                .FirstOrDefaultAsync(u => u.ProfileHandle == profileHandle);
            
            if (user == null)
            {
                return NotFound();
            }

            var currentUserId = _userManager.GetUserId(User);

            var model = new PublicProfileViewModel
            {
                FullName = user.FullName,
                ProfileHandle = user.ProfileHandle,
                PhotoPath = user.PhotoPath,
                UserType = user.UserType,
                Course = user.Course,
                YearLevel = user.YearLevel,
                ContactPreference = user.ContactPreference,
                IsVerifiedStudent = user.UserType == UserType.Student && user.EmailConfirmed,
                IsOwner = currentUserId != null && currentUserId == user.Id,
                IsSeller = await _userManager.IsInRoleAsync(user, "Seller"),
                SellerProfile = user.SellerProfile
            };

            return View(model);
        }
    }

    public class PublicProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string ProfileHandle { get; set; } = string.Empty;
        public string? PhotoPath { get; set; }
        public UserType UserType { get; set; }
        public string? Course { get; set; }
        public int? YearLevel { get; set; }
        public ContactMethod ContactPreference { get; set; }
        public bool IsVerifiedStudent { get; set; }
        public bool IsOwner { get; set; }
        public bool IsSeller { get; set; }
        public SellerProfile? SellerProfile { get; set; }

    }
}
