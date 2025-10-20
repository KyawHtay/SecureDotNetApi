using Api.Models;
using Microsoft.AspNetCore.Identity;

namespace Api.Data;

public static class RoleSeeder
{
    private static readonly string[] Roles = ["Admin", "User", "Guest"];

    public static async Task SeedAsync(IServiceProvider sp)
    {
        using var scope = sp.CreateScope();
        var roleMgr = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
        var userMgr = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

        foreach (var role in Roles)
            if (!await roleMgr.RoleExistsAsync(role))
                await roleMgr.CreateAsync(new IdentityRole(role));

        // Optional: seed an admin
        const string adminEmail = "admin@example.com";
        var admin = await userMgr.FindByEmailAsync(adminEmail);
        if (admin is null)
        {
            admin = new ApplicationUser { Email = adminEmail, UserName = "admin", EmailConfirmed = true };
            var created = await userMgr.CreateAsync(admin, "Admin123!");
            if (created.Succeeded)
                await userMgr.AddToRoleAsync(admin, "Admin");
        }
    }
}
