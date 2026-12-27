using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;
using AnimeStream.Buisnes.ViewModels.WatchVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class WatchService : IWatchService
    {
        private readonly AppDbContext _context;
        private readonly IUserService _userService;
        private readonly ICommentService _commentService;
        private readonly IFileService _fileService;
        private readonly IEpisodeService _episodeService;

        public WatchService(AppDbContext context, IUserService userService, ICommentService commentService, IFileService fileService, IEpisodeService episodeService)
        {
            _context = context;
            _userService = userService;
            _commentService = commentService;
            _fileService = fileService;
            _episodeService = episodeService;
        }

        public async Task<WatchVM?> GetAsync(int episodeId, string? userId, bool isAdmin)
        {
            var vm = await _context.Episodes
                .Where(x => x.Id == episodeId)
                .Select(x => new WatchVM
                {
                    Episode = new EpisodeVM
                    {
                        Id = x.Id,
                        EpisodeNumber = x.EpisodeNumber,
                        SeasonNumber = x.Season.SeasonNumber,
                        Title = x.Title,
                        ThumbnailUrl = x.ThumbnailUrl ?? x.Season.Anime.BannerUrl ?? x.Season.Anime.PosterUrl,
                        DurationSeconds = x.DurationSeconds,
                        ViewCount = x.ViewCount,
                        IsPremium = x.IsPremium,
                        CreatedAt = x.CreatedAt,
                        AnimeId = x.Season.AnimeId,
                        AnimeTitle = x.Season.Anime.Title,
                        Color = x.Season.Anime.Color
                    },
                    PosterUrl = x.Season.Anime.PosterUrl,
                    BannerUrl = x.Season.Anime.BannerUrl,
                    SeasonTitle = x.Season.Title,
                    TrailerId = x.VideoUrl.StartsWith("demo-") ? x.YouTubeId ?? x.Season.Anime.TrailerId : null,
                    LikeCount = x.Likes.Count,
                    IsLiked = x.Likes.Any(l => l.AppUserId == userId)
                })
                .FirstOrDefaultAsync();

            if (vm == null)
                return null;

            vm.CanWatch = await CheckAccessAsync(vm.Episode.IsPremium, userId, isAdmin);
            vm.Seasons = await _episodeService.GetListAsync(vm.Episode.AnimeId, userId);
            vm.Comments = await _commentService.GetAllAsync(episodeId, userId, isAdmin);
            vm.CommentCount = vm.Comments.Count + vm.Comments.Sum(x => x.Replies.Count);

            var episodes = vm.Seasons.SelectMany(x => x.Episodes).ToList();
            var index = episodes.FindIndex(x => x.Id == episodeId);

            if (index > 0)
                vm.PreviousEpisodeId = episodes[index - 1].Id;
            if (index < episodes.Count - 1)
                vm.NextEpisode = episodes[index + 1];

            if (!episodes[index].IsFinished)
                vm.Episode.Position = episodes[index].Position;

            return vm;
        }

        public async Task<string?> GetVideoPathAsync(int episodeId)
        {
            var videoUrl = await _context.Episodes
                .Where(x => x.Id == episodeId)
                .Select(x => x.VideoUrl)
                .FirstOrDefaultAsync();

            if (videoUrl == null)
                return null;

            var path = _fileService.GetVideoPath(videoUrl);
            return File.Exists(path) ? path : null;
        }

        public async Task<bool> CanWatchAsync(int episodeId, string? userId, bool isAdmin)
        {
            var isPremium = await _context.Episodes
                .Where(x => x.Id == episodeId)
                .Select(x => x.IsPremium)
                .FirstOrDefaultAsync();

            return await CheckAccessAsync(isPremium, userId, isAdmin);
        }

        public async Task AddViewAsync(int episodeId)
        {
            var animeId = await _context.Episodes
                .Where(x => x.Id == episodeId)
                .Select(x => (int?)x.Season.AnimeId)
                .FirstOrDefaultAsync();

            if (animeId == null)
                return;

            await _context.Episodes
                .Where(x => x.Id == episodeId)
                .ExecuteUpdateAsync(x => x.SetProperty(e => e.ViewCount, e => e.ViewCount + 1));

            await _context.Animes
                .Where(x => x.Id == animeId)
                .ExecuteUpdateAsync(x => x.SetProperty(a => a.ViewCount, a => a.ViewCount + 1));
        }

        public async Task<bool> ExistsAsync(int episodeId)
        {
            return await _context.Episodes.AnyAsync(x => x.Id == episodeId);
        }

        public async Task<bool> ToggleLikeAsync(int episodeId, string userId)
        {
            var deleted = await _context.EpisodeLikes
                .Where(x => x.EpisodeId == episodeId && x.AppUserId == userId)
                .ExecuteDeleteAsync();

            if (deleted > 0)
                return false;

            try
            {
                await _context.EpisodeLikes.AddAsync(new EpisodeLike { EpisodeId = episodeId, AppUserId = userId });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return true;
            }

            return true;
        }

        public async Task<int> GetLikeCountAsync(int episodeId)
        {
            return await _context.EpisodeLikes.CountAsync(x => x.EpisodeId == episodeId);
        }

        public async Task SaveProgressAsync(int episodeId, string userId, int position, int duration)
        {
            if (position < 0 || duration <= 0)
                return;

            position = Math.Min(position, duration);
            var isFinished = position >= duration * 0.92;

            var updated = await _context.WatchHistories
                .Where(x => x.EpisodeId == episodeId && x.AppUserId == userId)
                .ExecuteUpdateAsync(x => x
                    .SetProperty(h => h.Position, position)
                    .SetProperty(h => h.IsFinished, isFinished)
                    .SetProperty(h => h.UpdatedAt, DateTime.UtcNow));

            if (updated > 0)
                return;

            try
            {
                await _context.WatchHistories.AddAsync(new WatchHistory
                {
                    EpisodeId = episodeId,
                    AppUserId = userId,
                    Position = position,
                    IsFinished = isFinished
                });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return;
            }
        }

        private async Task<bool> CheckAccessAsync(bool isPremium, string? userId, bool isAdmin)
        {
            return !isPremium || isAdmin || await _userService.IsPremiumAsync(userId);
        }
    }
}
