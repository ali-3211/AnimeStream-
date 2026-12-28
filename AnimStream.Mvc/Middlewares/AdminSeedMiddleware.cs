using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using Microsoft.AspNetCore.Identity;

namespace AnimeStream.Mvc.Middlewares
{
    public static class AdminSeedMiddleware
    {
        public static async Task UseAdminSeedAsync(this WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var userManager = scope.ServiceProvider.GetRequiredService<UserManager<AppUser>>();
            var roleManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

            foreach (var role in Enum.GetNames<UserRole>())
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            var admins = await userManager.GetUsersInRoleAsync(nameof(UserRole.Admin));
            if (admins.Count > 0)
                return;

            var admin = new AppUser
            {
                FullName = app.Configuration["AdminAccount:FullName"]!,
                UserName = app.Configuration["AdminAccount:UserName"],
                Email = app.Configuration["AdminAccount:Email"],
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, app.Configuration["AdminAccount:Password"]!);
            if (!result.Succeeded)
                throw new Exception(result.Errors.First().Description);

            await userManager.AddToRoleAsync(admin, nameof(UserRole.Admin));
        }
    }
}
