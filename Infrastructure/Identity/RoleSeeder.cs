using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Seed
{
    public static class RoleSeeder
    {
        private static readonly string[] Roles = new[] { "Admin", "Client", "Conseiller" , "BackOffice" };

        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedAdminUserAsync(UserManager<UtilisateurIdentity> userManager, RoleManager<IdentityRole> roleManager)
        {
            var adminEmail = "admin@system.com";
            var adminPassword = "Admin@123"; // Change ce mot de passe en prod

            if (await userManager.FindByEmailAsync(adminEmail) == null)
            {
                var adminUser = new UtilisateurIdentity
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(adminUser, adminPassword);
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, "Admin");
                }
            }
        }
    }
}
