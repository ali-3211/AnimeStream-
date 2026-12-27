using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.AccountVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IAccountService
    {
        Task<List<string>> RegisterAsync(RegisterVM vm);
        Task<Result> LoginAsync(LoginVM vm);
        Task LogoutAsync();
        Task<ProfileVM?> GetProfileAsync(string userId);
        Task<Result> UpdateProfileAsync(string userId, ProfileUpdateVM vm);
        Task<List<string>> ChangePasswordAsync(string userId, ChangePasswordVM vm);
    }
}
