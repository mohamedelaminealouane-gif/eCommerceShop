using ECommerceShop.Models;
using Microsoft.AspNetCore.Identity;

namespace ECommerceShop.Data;

public static class IdentitySeeder
{
    public const string DefaultAdminEmail = "admin@powerzone.tn";
    public const string DefaultAdminPassword = "Admin@12345"; // uniquement pour le développement local

    public static async Task SeedAsync(IServiceProvider sp)
    {
        // En production : variables d'environnement ADMIN_EMAIL et ADMIN_PASSWORD
        var config = sp.GetRequiredService<IConfiguration>();
        var env = sp.GetRequiredService<IWebHostEnvironment>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("IdentitySeeder");
        var adminEmail = config["ADMIN_EMAIL"] is { Length: > 0 } e ? e : DefaultAdminEmail;
        var adminPassword = config["ADMIN_PASSWORD"];
        if (string.IsNullOrEmpty(adminPassword))
        {
            if (!env.IsDevelopment())
            {
                logger.LogWarning("ADMIN_PASSWORD non défini : aucun compte admin créé.");
                return;
            }
            adminPassword = DefaultAdminPassword;
        }

        var roles = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var users = sp.GetRequiredService<UserManager<ApplicationUser>>();

        if (!await roles.RoleExistsAsync("Admin"))
            await roles.CreateAsync(new IdentityRole("Admin"));

        var admin = await users.FindByEmailAsync(adminEmail);
        if (admin == null)
        {
            admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true,
                FirstName = "Admin",
                LastName = "PowerZone"
            };
            var result = await users.CreateAsync(admin, adminPassword);
            if (!result.Succeeded)
            {
                logger.LogError("Création de l'admin impossible : {Errors}",
                    string.Join("; ", result.Errors.Select(x => x.Description)));
                return;
            }
        }

        if (!await users.IsInRoleAsync(admin, "Admin"))
            await users.AddToRoleAsync(admin, "Admin");
    }
}