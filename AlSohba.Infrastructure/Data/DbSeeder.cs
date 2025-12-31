using AlSohba.Domain.Entities;
using Microsoft.AspNetCore.Identity;

namespace AlSohba.Infrastructure.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            const string adminRole = "Admin";
            const string adminUserName = "admin";
            const string adminEmail = "admin@alsohba.com";
            const string adminPassword = "Admin@12345";

            // Role
            if (!await roleManager.RoleExistsAsync(adminRole))
                await roleManager.CreateAsync(new IdentityRole(adminRole));

            // User
            var user = await userManager.FindByNameAsync(adminUserName);
            if (user == null)
            {
                user = new ApplicationUser { UserName = adminUserName, Email = adminEmail };
                await userManager.CreateAsync(user, adminPassword);
            }

            // Assign Role
            if (!await userManager.IsInRoleAsync(user, adminRole))
                await userManager.AddToRoleAsync(user, adminRole);
        }
    }
}
