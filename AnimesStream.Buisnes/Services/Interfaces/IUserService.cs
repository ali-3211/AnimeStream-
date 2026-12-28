using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Buisnes.DTOs.UserDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<string>> RegisterAsync(RegisterDto dto);
        Task<Result> LoginAsync(LoginDto dto);
        Task LogoutAsync();
        Task<ProfileDto?> GetProfileAsync(string userId);
        Task<Result> UpdateProfileAsync(string userId, ProfileUpdateDto dto);
        Task<List<string>> ChangePasswordAsync(string userId, ChangePasswordDto dto);
        Task<PaginatedDto<UserListDto>> GetAllAsync(string? search, int page);
        Task<Result> ChangeRoleAsync(string userId, UserRole role, string currentUserId);
        Task<Result> ChangeBanAsync(string userId, bool isBanned, string currentUserId);
        Task<bool> IsPremiumAsync(string? userId);
    }
}
