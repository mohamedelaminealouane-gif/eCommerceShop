using ECommerceShop.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerceShop.Data;

public static class IdentitySeeder
{
    public const string AdminEmail = "admin@powerzone.tn";
    public const string AdminPassword = "Admin@12345";

    public static async Task SeedAsync(IServiceProvider sp)
    {
        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roles.RoleExistsAsync("Admin"))
            await roles.CreateAsync(new IdentityRole("Admin"));

        var admin = await users.FindByEmailAsync(AdminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = AdminEmail,
                Email = AdminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "PowerZone"
            };
            var result = await users.CreateAsync(admin, AdminPassword);
            if (!result.Succeeded) return;
        }

        if (!await users.IsInRoleAsync(admin, "Admin"))
            await users.AddToRoleAsync(admin, "Admin");
    }
}