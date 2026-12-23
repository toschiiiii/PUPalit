using System.Text;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.EntityFrameworkCore;
using PUPalit.Models;
using PUPalit.Services;

namespace PUPalit.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminUsersController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IEmailService _email;

        public AdminUsersController(UserManager<ApplicationUser> userManager, IEmailService email)
        {
            _userManager = userManager;
            _email = email;
        }

        public async Task<IActionResult> Index()
        {
            var users = await _userManager.Users
                .OrderBy(u => u.LastName).ThenBy(u => u.FirstName)
                .ToListAsync();

            var rows = new List<UserRowViewModel>();
            foreach (var u in users)
            {
                rows.Add(new UserRowViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email ?? "",
                    StudentId = u.StudentId,
                    UserType = u.UserType,
                    EmailConfirmed = u.EmailConfirmed,
                    IsSuspended = await _userManager.IsLockedOutAsync(u),
                    Roles = string.Join(", ", await _userManager.GetRolesAsync(u))
                });
            }
            return View(rows);
        }

        // ---------- Suspend / unsuspend (FR-ARM-5) ----------
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Suspend(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            if (await _userManager.IsInRoleAsync(user, "Admin"))
            {
                TempData["Error"] = "Admin accounts cannot be suspended.";
                return RedirectToAction(nameof(Index));
            }

            await _userManager.SetLockoutEnabledAsync(user, true);
            await _userManager.SetLockoutEndDateAsync(user, DateTimeOffset.MaxValue);
            await _userManager.UpdateSecurityStampAsync(user);

            TempData["Success"] = $"{user.FullName} was suspended.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Unsuspend(string id)
        {
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound();

            await _userManager.SetLockoutEndDateAsync(user, null);
            await _userManager.ResetAccessFailedCountAsync(user);

            TempData["Success"] = $"{user.FullName} was unsuspended.";
            return RedirectToAction(nameof(Index));
        }

        // ---------- Create stall owner account (FR-UAM-6) ----------
        [HttpGet]
        public IActionResult CreateStallOwner() => View(new CreateStallOwnerViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStallOwner(CreateStallOwnerViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var email = model.Email.Trim().ToLowerInvariant();
            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,          // the admin vouches for them
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                UserType = UserType.LocalBusiness
            };

            // Generates a unique profile handle based on first and last name, with a random number suffix
            user.ProfileHandle = await ProfileHandleGenerator.GenerateAsync(_userManager, user.FirstName, user.LastName);

            var result = await _userManager.CreateAsync(user);   // no password yet
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            await _userManager.AddToRoleAsync(user, "Seller");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link = Url.Action("ResetPassword", "Account", new { code, email = user.Email }, Request.Scheme)!;

            await _email.SendAsync(user.Email!, "Your PUPalit stall account",
                $"<p>An admin created a PUPalit account for you. " +
                $"<a href=\"{link}\">Set your password</a> to log in.</p>");

            TempData["Success"] = $"Stall owner account created. A password link was sent to {user.Email}.";
            return RedirectToAction(nameof(Index));
        }
    }
}