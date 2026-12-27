using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Buisnes.ViewModels.DashboardVMs;
using AnimeStream.Buisnes.ViewModels.MembershipVMs;
using AnimeStream.Buisnes.ViewModels.UserVMs;
using AnimeStream.Core.Enums;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class DashboardService : IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardVM> GetAsync()
        {
            var now = DateTime.UtcNow;
            var monthStart = new DateTime(now.Year, now.Month, 1);

            return new DashboardVM
            {
                UserCount = await _context.Users.CountAsync(),
                PremiumCount = await _context.Users.CountAsync(x => x.PremiumUntil > now),
                AnimeCount = await _context.Animes.CountAsync(),
                EpisodeCount = await _context.Episodes.CountAsync(),
                CommentCount = await _context.Comments.CountAsync(),
                MonthlyIncome = await _context.Payments
                    .Where(x => x.Status == PaymentStatus.Paid && x.PaidAt >= monthStart)
                    .SumAsync(x => x.Amount),
                LastUsers = await _context.Users
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(5)
                    .Select(x => new UserListVM
                    {
                        Id = x.Id,
                        FullName = x.FullName,
                        UserName = x.UserName!,
                        Email = x.Email!,
                        AvatarUrl = x.AvatarUrl,
                        IsBanned = x.IsBanned,
                        CreatedAt = x.CreatedAt,
                        PremiumUntil = x.PremiumUntil
                    })
                    .ToListAsync(),
                LastPayments = await _context.Payments
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(5)
                    .Select(x => new PaymentVM
                    {
                        UserName = x.AppUser.UserName!,
                        PlanName = x.MembershipPlan.Name,
                        Amount = x.Amount,
                        Status = x.Status,
                        CreatedAt = x.CreatedAt
                    })
                    .ToListAsync(),
                TopAnimes = await _context.Animes
                    .OrderByDescending(x => x.ViewCount)
                    .Take(5)
                    .Select(x => new AnimeListVM
                    {
                        Id = x.Id,
                        Title = x.Title,
                        PosterUrl = x.PosterUrl,
                        ViewCount = x.ViewCount
                    })
                    .ToListAsync()
            };
        }
    }
}
