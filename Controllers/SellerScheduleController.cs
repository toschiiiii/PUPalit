
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.EntityFrameworkCore;
using PUPalit.Data;

using PUPalit.Models;

namespace PUPalit.Controllers;

[Authorize(Roles = "Seller")]
public class SellerScheduleController : Controller
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public SellerScheduleController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    // Load the seller's time slots, the lagoon zones to choose from, and their "selling today" status
    private async Task<SellerSchedulePageViewModel?> BuildPageAsync(string userId, SellerScheduleViewModel? newTimeSlot = null)
    {
        var profile = await _context.SellerProfiles
            .AsNoTracking()
            .Include(s => s.Schedules)
                .ThenInclude(z => z.LagoonZone)
            .FirstOrDefaultAsync(s => s.SellerId == userId);

        if (profile == null) 
        { 
            return null; 
        }

        return new SellerSchedulePageViewModel
        {
            Schedules = profile.Schedules.OrderBy(s => s.SortOrder).ThenBy(s => s.StartTime).ToList(),
            LagoonZones = await _context.LagoonZones.AsNoTracking().OrderBy(z => z.Name).ToListAsync(),
            NewTimeSlot = newTimeSlot ?? new SellerScheduleViewModel()
        };
    }
    
    // Show the seller's time slots
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();
        }

        var page = await BuildPageAsync(user.Id);

        if (page == null)
        {
            return RedirectToAction("Create", "SellerProfile");
        }

        return View(page);
    }

    // Save a new time slot for the seller
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Add([Bind(Prefix = nameof(SellerSchedulePageViewModel.NewTimeSlot))] SellerScheduleViewModel slot)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();
        }

        var profile = await _context.SellerProfiles
            .Include(s => s.Schedules)
            .FirstOrDefaultAsync(s => s.SellerId == user.Id);

        if (profile == null)
        {
            return RedirectToAction("Create", "SellerProfile");
        }

        var key = nameof(SellerSchedulePageViewModel.NewTimeSlot);

        if (slot.EndTime <= slot.StartTime)
        {
            ModelState.AddModelError($"{key}.{nameof(slot.EndTime)}", "End time must be after start time.");
        }

        if (slot.LagoonZoneId != null && !await _context.LagoonZones.AnyAsync(z => z.Id == slot.LagoonZoneId))
        {
            ModelState.AddModelError($"{key}.{nameof(slot.LagoonZoneId)}", "Please choose a valid lagoon zone.");
        }

        if (profile.Schedules.Any(s => s.Day == slot.Day && slot.StartTime < s.EndTime && s.StartTime < slot.EndTime))
        {
            ModelState.AddModelError(string.Empty, "This time slot conflicts with an existing schedule.");
        }

        if (!ModelState.IsValid)
        {
            var page = await BuildPageAsync(user.Id, slot);
            return View(nameof(Index), page);
        }

        profile.Schedules.Add(new SellerSchedule
        {
            Day = slot.Day,
            StartTime = slot.StartTime,
            EndTime = slot.EndTime,
            LagoonZoneId = slot.LagoonZoneId
        }
        );

        await _context.SaveChangesAsync();

        return RedirectToAction(nameof(Index));
    }

    // Allows the seller to remove an existing time slot
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();
        }

        var slot = await _context.SellerSchedules
            .FirstOrDefaultAsync(s => s.Id == id && s.SellerProfile!.SellerId == user.Id);

        if (slot != null)
        {
            _context.SellerSchedules.Remove(slot);
            await _context.SaveChangesAsync();
        }

        return RedirectToAction(nameof(Index));
    }

    // Allows the seller to mark themselves as "selling today"
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> ToggleSellingToday()
    {
        var user = await _userManager.GetUserAsync(User);

        if (user == null)
        {
            return Challenge();
        }

        var profile = await _context.SellerProfiles
            .FirstOrDefaultAsync(s => s.SellerId == user.Id);

        if (profile == null)
        {
            return RedirectToAction("Create", "SellerProfile");
        }

        profile.SellingTodayDate = profile.IsSellingToday ? null : SellerProfile.PhilippineToday();

        await _context.SaveChangesAsync();

        return RedirectToAction("Index", "Profile", new
        {
            profileHandle = user.ProfileHandle
        }
        );
    }
}
