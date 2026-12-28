using GymManagementSystemFull.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagementSystemFull.DataSeeding
{
    public static class IdentityDataSeeding
    {
        public static async Task SeedIdentityAsync(UserManager<ApplicationUser> userManager,
            RoleManager<IdentityRole> roleManager,
            ILogger logger,
            string? adminPassword)
        {
            if (!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            if (userManager.Users.Any())
                return;

            if (string.IsNullOrWhiteSpace(adminPassword))
            {
                logger.LogWarning("SeedAdmin:Password is not set. Users were not seeded.");
                return;
            }

            var superAdmin = new ApplicationUser()
            {
                FirstName = "Mariam",
                LastName = "Ashraf",
                Email = "superadmin@gym.com",
                UserName = "Mariam_Ashraf",
                PhoneNumber = "01000000001",
            };
            var admin01 = new ApplicationUser()
            {
                FirstName = "Zyad",
                LastName = "Ahmed",
                Email = "admin1@gym.com",
                UserName = "Ziad_Ahmed",
                PhoneNumber = "01000000002",
            };
            var admin02 = new ApplicationUser()
            {
                FirstName = "Hassan",
                LastName = "Ahmed",
                Email = "admin2@gym.com",
                UserName = "Hassan_Ahmed",
                PhoneNumber = "01000000003",
            };

            var result = await userManager.CreateAsync(superAdmin, adminPassword);
            if (result.Succeeded)
                await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");

            var result01 = await userManager.CreateAsync(admin01, adminPassword);
            if (result01.Succeeded)
                await userManager.AddToRoleAsync(admin01, "Admin");

            var result02 = await userManager.CreateAsync(admin02, adminPassword);
            if (result02.Succeeded)
                await userManager.AddToRoleAsync(admin02, "Admin");

            logger.LogInformation("Users and roles seeded successfully");
        }
    }
}