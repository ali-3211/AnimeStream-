using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using AnimeStream.Buisnes.ViewModels.UserVMs;
using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IUserService
    {
        Task<PaginatedVM<UserListVM>> GetAllAsync(string? search, int page);
        Task<Result> ChangeRoleAsync(string userId, UserRole role, string currentUserId);
        Task<Result> ChangeBanAsync(string userId, bool isBanned, string currentUserId);
        Task<bool> IsPremiumAsync(string? userId);
    }
}
