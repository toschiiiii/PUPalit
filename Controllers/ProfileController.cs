using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;
using PUPalit.Models;

namespace PUPalit.Controllers
{
    public class ProfileController : Controller
    {
        private readonly AppDbContext _context;
        public ProfileController(AppDbContext context)
        {
            _context = context;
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
                .FirstOrDefaultAsync(u => u.ProfileHandle == profileHandle);
            
            if (user == null)
            {
                return NotFound();
            }

            var model = new PublicProfileViewModel
            {
                FullName = user.FullName,
                ProfileHandle = user.ProfileHandle,
                UserType = user.UserType,
                Course = user.Course,
                YearLevel = user.YearLevel,
                ContactPreference = user.ContactPreference,
                IsVerifiedStudent = user.UserType == UserType.Student && user.EmailConfirmed
            };

            return View(model);
        }
    }

    public class PublicProfileViewModel
    {
        public string FullName { get; set; } = string.Empty;
        public string ProfileHandle { get; set; } = string.Empty;
        public UserType UserType { get; set; }
        public string? Course { get; set; }
        public int? YearLevel { get; set; }
        public ContactMethod ContactPreference { get; set; }
        public bool IsVerifiedStudent { get; set; }
    }
}
