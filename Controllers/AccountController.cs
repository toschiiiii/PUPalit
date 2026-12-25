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
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IEmailService _email;
        private readonly IWebHostEnvironment _env;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IEmailService email,
            IWebHostEnvironment env)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _email = email;
            _env = env;
        }

        // ---------- Register (FR-UAM-1, FR-UAM-2) ----------
        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid) return View(model);
            if (!ProgramOption.IsValid(model.College, model.Course))
            {
                ModelState.AddModelError(nameof(model.Course), "Please choose a college and a program from the list.");
                return View(model);
            }

            var email = model.Email.Trim().ToLowerInvariant();
            var studentId = model.StudentId.Trim().ToUpperInvariant();

            if (await _userManager.Users.AnyAsync(u => u.StudentId == studentId))
            {
                ModelState.AddModelError(nameof(model.StudentId), "This student ID is already registered.");
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = email,
                Email = email,
                FirstName = model.FirstName.Trim(),
                LastName = model.LastName.Trim(),
                StudentId = studentId,
                College = model.College,
                Course = model.Course,
                YearLevel = model.YearLevel!.Value,
                UserType = UserType.Student
            };

            // Generates a unique profile handle based on first and last name, with a random number suffix
            user.ProfileHandle = await ProfileHandleGenerator.GenerateAsync(_userManager, user.FirstName, user.LastName);

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var error in result.Errors)
                    ModelState.AddModelError(string.Empty, error.Description);
                return View(model);
            }

            // Every student is a Buyer; students who sell get both roles
            await _userManager.AddToRoleAsync(user, "Buyer");
            if (model.WantsToSell)
                await _userManager.AddToRoleAsync(user, "Seller");

            await SendConfirmationEmailAsync(user);

            return Message("Check your email",
                $"We sent a verification link to {user.Email}. Click it to activate your account.");
        }

        [HttpGet]
        public async Task<IActionResult> ConfirmEmail(string? userId, string? code)
        {
            if (userId == null || code == null) return RedirectToAction("Index", "Home");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            string token;
            try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(code)); }
            catch (FormatException) { return Message("Invalid link", "This verification link is not valid."); }

            var result = await _userManager.ConfirmEmailAsync(user, token);
            return result.Succeeded
                ? Message("Email verified", "Your account is active. You can now log in.")
                : Message("Verification failed", "This link is invalid or has expired.");
        }

        // ---------- Login / Logout (FR-UAM-3) ----------
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            if (!ModelState.IsValid) return View(model);
            

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());

            var result = await _signInManager.PasswordSignInAsync(
                user?.UserName ?? model.Email, model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
                return Url.IsLocalUrl(returnUrl) ? Redirect(returnUrl!) : RedirectToAction("Index", "Home");

            if (result.IsLockedOut)
                ModelState.AddModelError(string.Empty, "Too many failed attempts. Try again in a few minutes.");
            else if (result.IsNotAllowed)
                ModelState.AddModelError(string.Empty, "Please verify your email before logging in.");
            else
                ModelState.AddModelError(string.Empty, "Invalid email or password.");

            return View(model);
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied() =>
            Message("Access denied", "You do not have permission to view this page.");

        // ---------- Forgot / Reset password (FR-UAM-5) ----------
        [HttpGet]
        public IActionResult ForgotPassword() => View(new ForgotPasswordViewModel());

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email.Trim());
            if (user != null && await _userManager.IsEmailConfirmedAsync(user))
            {
                var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                await SendResetEmailAsync(user, token);
            }

            // Same message either way so emails can't be guessed
            return Message("Check your email",
                "If an account exists for that email, we sent a password reset link.");
        }

        [HttpGet]
        public IActionResult ResetPassword(string? code, string? email)
        {
            if (code == null || email == null) return BadRequest();
            return View(new ResetPasswordViewModel { Code = code, Email = email });
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = await _userManager.FindByEmailAsync(model.Email);
            if (user == null)
                return Message("Password reset", "Your password has been reset.");

            string token;
            try { token = Encoding.UTF8.GetString(WebEncoders.Base64UrlDecode(model.Code)); }
            catch (FormatException) { return Message("Invalid link", "This reset link is not valid."); }

            var result = await _userManager.ResetPasswordAsync(user, token, model.Password);
            if (result.Succeeded)
                return Message("Password reset", "Your password has been reset. You can now log in.");

            foreach (var error in result.Errors)
                ModelState.AddModelError(string.Empty, error.Description);
            return View(model);
        }

        // ---------- Edit profile (FR-UAM-4) ----------
        [Authorize, HttpGet]
        public async Task<IActionResult> Profile()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            return View(new ProfileViewModel
            {
                FirstName = user.FirstName,
                LastName = user.LastName,
                College = user.College ?? string.Empty,
                Course = user.Course ?? string.Empty,
                YearLevel = user.YearLevel,
                ContactPreference = user.ContactPreference,
                PhotoPath = user.PhotoPath,
                ProfileHandle = user.ProfileHandle
            });
        }

        [Authorize, HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Profile(ProfileViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return NotFound();

            model.PhotoPath = user.PhotoPath;
            if (!ModelState.IsValid) return View(model);

            if (!ProgramOption.IsValid(model.College, model.Course))
            {
                ModelState.AddModelError(nameof(model.Course), "Please choose a college and a program from the list.");
                return View(model);
            }

            if (model.Photo is { Length: > 0 })
            {
                var ext = Path.GetExtension(model.Photo.FileName).ToLowerInvariant();
                string[] allowed = [".jpg", ".jpeg", ".png", ".webp"];
                if (!allowed.Contains(ext) || model.Photo.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(model.Photo), "Only JPG, PNG, or WEBP up to 2 MB.");
                    return View(model);
                }

                var folder = Path.Combine(_env.WebRootPath, "uploads", "profiles");
                Directory.CreateDirectory(folder);
                var fileName = $"{Guid.NewGuid():N}{ext}";   // renamed on upload
                await using (var stream = System.IO.File.Create(Path.Combine(folder, fileName)))
                {
                    await model.Photo.CopyToAsync(stream);
                }
                user.PhotoPath = $"/uploads/profiles/{fileName}";
            }

            user.FirstName = model.FirstName.Trim();
            user.LastName = model.LastName.Trim();
            user.College = model.College;
            user.Course = model.Course?.Trim();
            user.YearLevel = model.YearLevel;
            user.ContactPreference = model.ContactPreference;

            await _userManager.UpdateAsync(user);

            TempData["Success"] = "Profile updated.";
            return RedirectToAction(nameof(Profile));
        }

        // ---------- helpers ----------
        private IActionResult Message(string title, string text)
        {
            ViewData["Title"] = title;
            ViewData["Text"] = text;
            return View("Message");
        }

        private async Task SendConfirmationEmailAsync(ApplicationUser user)
        {
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link = Url.Action(nameof(ConfirmEmail), "Account",
                new { userId = user.Id, code }, Request.Scheme)!;

            await _email.SendAsync(user.Email!, "Verify your PUPalit account",
                $"<p>Hi {System.Net.WebUtility.HtmlEncode(user.FirstName)},</p>" +
                $"<p>Click <a href=\"{link}\">here</a> to verify your PUPalit account.</p>");
        }

        private async Task SendResetEmailAsync(ApplicationUser user, string token)
        {
            var code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var link = Url.Action(nameof(ResetPassword), "Account",
                new { code, email = user.Email }, Request.Scheme)!;

            await _email.SendAsync(user.Email!, "Reset your PUPalit password",
                $"<p>Click <a href=\"{link}\">here</a> to set a new password.</p>");
        }
    }
}