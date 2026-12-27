using AnimeStream.Buisnes.ViewModels.WatchVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IWatchService
    {
        Task<WatchVM?> GetAsync(int episodeId, string? userId, bool isAdmin);
        Task<string?> GetVideoPathAsync(int episodeId);
        Task<bool> CanWatchAsync(int episodeId, string? userId, bool isAdmin);
        Task AddViewAsync(int episodeId);
        Task<bool> ExistsAsync(int episodeId);
        Task<bool> ToggleLikeAsync(int episodeId, string userId);
        Task<int> GetLikeCountAsync(int episodeId);
        Task SaveProgressAsync(int episodeId, string userId, int position, int duration);
    }
}
