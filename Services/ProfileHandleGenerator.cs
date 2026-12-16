using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using PUPalit.Models;

namespace PUPalit.Services;
public static class ProfileHandleGenerator
{
    public static async Task<string> GenerateAsync(UserManager<ApplicationUser> userManager, string firstName, string lastName)
    {
        var cleanFirstName = firstName.ToLowerInvariant()
            .Replace(" ", "").Replace(".", "").Replace("-", "").Replace("_", "");
        var cleanLastName = lastName.ToLowerInvariant()
            .Replace(" ", "").Replace(".", "").Replace("-", "").Replace("_", "");

        string handle;
        do
        {
            handle = $"{cleanFirstName}.{cleanLastName}{Random.Shared.Next(1000, 9999)}";
        } while (await userManager.Users.AnyAsync(u => u.ProfileHandle == handle));

        return handle;
    }
}
