using AboutMeWeb.Common;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AboutMeWeb.Data.Seeding
{
    public static class IdentitySeeder
    {
        public static async Task SeedAsync(IServiceProvider services, IConfiguration configuration)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await SeedRolesAsync(roleManager);
            await SeedAdminAsync(userManager, configuration);
            await AddUserRoleToOldUsersAsync(userManager);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { RoleConstants.Administrator, RoleConstants.User };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        private static async Task SeedAdminAsync(UserManager<ApplicationUser> userManager, IConfiguration configuration)
        {
            var userName = configuration["AdminAccount:UserName"];
            var email = configuration["AdminAccount:Email"];
            var password = configuration["AdminAccount:Password"];

            if (string.IsNullOrEmpty(userName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                return;
            }

            var admin = await userManager.FindByNameAsync(userName)
                ?? await userManager.FindByEmailAsync(email);

            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = userName,
                    Email = email,
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, password);

                if (!result.Succeeded)
                {
                    var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Admin account was not created: {errors}");
                }
            }
            else
            {
                await UpdateAdminAsync(userManager, admin, email, password);
            }

            if (!await userManager.IsInRoleAsync(admin, RoleConstants.Administrator))
            {
                await userManager.AddToRoleAsync(admin, RoleConstants.Administrator);
            }
        }

        private static async Task UpdateAdminAsync(UserManager<ApplicationUser> userManager, ApplicationUser admin, string email, string password)
        {
            if (admin.Email != email)
            {
                admin.Email = email;
                admin.EmailConfirmed = true;
                await userManager.UpdateAsync(admin);
            }

            if (!await userManager.CheckPasswordAsync(admin, password))
            {
                var token = await userManager.GeneratePasswordResetTokenAsync(admin);
                await userManager.ResetPasswordAsync(admin, token, password);
            }
        }

        private static async Task AddUserRoleToOldUsersAsync(UserManager<ApplicationUser> userManager)
        {
            var users = await userManager.Users.ToListAsync();

            foreach (var user in users)
            {
                var roles = await userManager.GetRolesAsync(user);

                if (roles.Count == 0)
                {
                    await userManager.AddToRoleAsync(user, RoleConstants.User);
                }
            }
        }
    }
}
