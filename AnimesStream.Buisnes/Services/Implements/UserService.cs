using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using AnimeStream.Buisnes.ViewModels.UserVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Dal.Context;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class UserService : IUserService
    {
        private const int PageSize = 15;

        private readonly AppDbContext _context;
        private readonly UserManager<AppUser> _userManager;

        public UserService(AppDbContext context, UserManager<AppUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public async Task<PaginatedVM<UserListVM>> GetAllAsync(string? search, int page)
        {
            var query = _context.Users.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.FullName.Contains(search) || x.UserName!.Contains(search) || x.Email!.Contains(search));
            }

            var count = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)PageSize));
            page = Math.Clamp(page, 1, totalPages);

            var users = await query
                .OrderByDescending(x => x.CreatedAt)
                .Skip((page - 1) * PageSize)
                .Take(PageSize)
                .Select(x => new UserListVM
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    UserName = x.UserName!,
                    Email = x.Email!,
                    AvatarUrl = x.AvatarUrl,
                    IsBanned = x.IsBanned,
                    CreatedAt = x.CreatedAt,
                    PremiumUntil = x.PremiumUntil,
                    Role = _context.UserRoles
                        .Where(ur => ur.UserId == x.Id)
                        .Join(_context.Roles, ur => ur.RoleId, r => r.Id, (ur, r) => r.Name)
                        .FirstOrDefault()
                })
                .ToListAsync();

            return new PaginatedVM<UserListVM>
            {
                Items = users,
                Page = page,
                TotalPages = totalPages,
                TotalCount = count
            };
        }

        public async Task<Result> ChangeRoleAsync(string userId, UserRole role, string currentUserId)
        {
            if (!Enum.IsDefined(role))
                return Result.Fail("Belə rol yoxdur");

            if (userId == currentUserId)
                return Result.Fail("Öz rolunu dəyişə bilməzsən");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Fail("İstifadəçi tapılmadı");

            var roles = await _userManager.GetRolesAsync(user);
            if (roles.Count == 1 && roles[0] == role.ToString())
                return Result.Ok($"{user.UserName} onsuz da {role} rolundadır");

            using var transaction = await _context.Database.BeginTransactionAsync();

            await _userManager.RemoveFromRolesAsync(user, roles);
            var result = await _userManager.AddToRoleAsync(user, role.ToString());

            if (!result.Succeeded)
                return Result.Fail(result.Errors.First().Description);

            await transaction.CommitAsync();
            return Result.Ok($"{user.UserName} indi {role} rolundadır");
        }

        public async Task<Result> ChangeBanAsync(string userId, bool isBanned, string currentUserId)
        {
            if (userId == currentUserId)
                return Result.Fail("Öz hesabını bağlaya bilməzsən");

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                return Result.Fail("İstifadəçi tapılmadı");

            user.IsBanned = isBanned;
            var result = await _userManager.UpdateSecurityStampAsync(user);

            if (!result.Succeeded)
                return Result.Fail(result.Errors.First().Description);

            return Result.Ok(isBanned ? $"{user.UserName} bağlandı" : $"{user.UserName} yenidən açıldı");
        }

        public async Task<bool> IsPremiumAsync(string? userId)
        {
            if (userId == null)
                return false;

            return await _context.Users.AnyAsync(x => x.Id == userId && x.PremiumUntil > DateTime.UtcNow);
        }
    }
}
