using Microsoft.AspNetCore.Identity;
using PUPalit.Models;

namespace PUPalit.Services;

public static class IdentitySeeder
{
    public static readonly string[] Roles = ["Buyer", "Seller", "Admin"];

    public static async Task SeedAsync(IServiceProvider services)
    {
        var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var config = services.GetRequiredService<IConfiguration>();

        foreach (var role in Roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        var email = config["Admin:Email"];
        var password = config["Admin:Password"];
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password)) return;

        var existingAdmin = await userManager.FindByEmailAsync(email);
        if (existingAdmin == null)
        {
            var admin = new ApplicationUser
            {
                UserName = email,
                Email = email,
                EmailConfirmed = true,
                FirstName = "PUPalit",
                LastName = "Admin",
                ProfileHandle = await ProfileHandleGenerator.GenerateAsync(userManager, "PUPalit", "Admin"),
                UserType = UserType.Student
            };  

            var result = await userManager.CreateAsync(admin, password);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(admin, "Admin");
        } 
        else if (string.IsNullOrWhiteSpace(existingAdmin.ProfileHandle))
        {
            existingAdmin.ProfileHandle = await ProfileHandleGenerator.GenerateAsync(userManager, existingAdmin.FirstName ?? "PUPalit", existingAdmin.LastName ?? "Admin");
            await userManager.UpdateAsync(existingAdmin);
        }
    }
}