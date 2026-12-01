using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Scantry.Data.Models;

namespace Scantry.Data
{
    public static class IdentitySeeder
    {
        public const string AdminRoleName = "Administrator";

        public static async Task SeedAdminAsync(IServiceProvider serviceProvider, string? adminEmail = null, string? adminPassword = null)
        {
            using var scope = serviceProvider.CreateScope();
            RoleManager<IdentityRole> roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            UserManager<ApplicationUser> userManager = scope.ServiceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            if (!await roleManager.RoleExistsAsync(AdminRoleName))
            {
                IdentityResult roleResult = await roleManager.CreateAsync(new IdentityRole(AdminRoleName));

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"Failed to create '{AdminRoleName}' role: {string.Join(", ", roleResult.Errors.Select(e => e.Description))}");
                }
            }

            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                ApplicationUser? user = await userManager.FindByEmailAsync(adminEmail);

                if (user == null && !string.IsNullOrWhiteSpace(adminPassword))
                {
                    user = await CreateAdminUserAsync(adminEmail, adminPassword, userManager);
                }

                if (user is not null && !await userManager.IsInRoleAsync(user, AdminRoleName))
                {
                    IdentityResult addResult = await userManager.AddToRoleAsync(user, AdminRoleName);

                    if (!addResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            $"Failed to assign '{AdminRoleName}' role to '{adminEmail}': {string.Join(", ", addResult.Errors.Select(e => e.Description))}");
                    }
                }
            }
        }

        private static async Task<ApplicationUser> CreateAdminUserAsync(string adminEmail, string adminPassword, UserManager<ApplicationUser> userManager)
        {
            ApplicationUser user = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };

            IdentityResult createResult = await userManager.CreateAsync(user, adminPassword);



            if (!createResult.Succeeded)
            {
                throw new InvalidOperationException(
                    $"Failed to create admin user '{adminEmail}': {string.Join(", ", createResult.Errors.Select(e => e.Description))}");
            }

            return user;
        }
    }
}