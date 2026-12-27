using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using Microsoft.AspNetCore.Identity;

namespace AnimeStream.Mvc.Middlewares
{
    public class AdminSeedMiddleware
    {
        private static readonly SemaphoreSlim _lock = new SemaphoreSlim(1, 1);
        private static bool _isReady;

        private readonly RequestDelegate _next;
        private readonly IConfiguration _configuration;

        public AdminSeedMiddleware(RequestDelegate next, IConfiguration configuration)
        {
            _next = next;
            _configuration = configuration;
        }

        public async Task InvokeAsync(HttpContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!_isReady)
            {
                await _lock.WaitAsync();

                try
                {
                    if (!_isReady)
                    {
                        await CreateRolesAsync(roleManager);
                        await CreateAdminAsync(userManager);
                        _isReady = true;
                    }
                }
                finally
                {
                    _lock.Release();
                }
            }

            await _next(context);
        }

        private static async Task CreateRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in Enum.GetNames<UserRole>())
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }
        }

        private async Task CreateAdminAsync(UserManager<AppUser> userManager)
        {
            var admins = await userManager.GetUsersInRoleAsync(nameof(UserRole.Admin));
            if (admins.Count > 0)
                return;

            var admin = new AppUser
            {
                FullName = _configuration["AdminAccount:FullName"]!,
                UserName = _configuration["AdminAccount:UserName"],
                Email = _configuration["AdminAccount:Email"],
                EmailConfirmed = true
            };

            var result = await userManager.CreateAsync(admin, _configuration["AdminAccount:Password"]!);
            if (!result.Succeeded)
                throw new InvalidOperationException(string.Join(", ", result.Errors.Select(x => x.Description)));

            await userManager.AddToRoleAsync(admin, nameof(UserRole.Admin));
        }
    }
}
