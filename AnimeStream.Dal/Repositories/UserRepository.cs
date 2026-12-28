using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Dal.Repositories
{
    public class UserRepository : GenericUserRepositories<AppUser>, IUserRepositories
    {
        private readonly AppDbContext _context;

        public UserRepository(AppDbContext context, UserManager<AppUser> userManager, SignInManager<AppUser> signInManager) : base(userManager, signInManager)
        {
            _context = context;
        }

        public async Task<Dictionary<string, string>> GetRoleNamesAsync(List<string> userIds)
        {
            var roles = await _context.Roles.ToDictionaryAsync(x => x.Id, x => x.Name!);
            var userRoles = await _context.UserRoles.Where(x => userIds.Contains(x.UserId)).ToListAsync();

            var result = new Dictionary<string, string>();
            foreach (var item in userRoles)
                result[item.UserId] = roles[item.RoleId];

            return result;
        }
    }
}
