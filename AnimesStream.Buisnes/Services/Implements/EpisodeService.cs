using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;
using AnimeStream.Buisnes.ViewModels.SeasonVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class EpisodeService : IEpisodeService
    {
        private const string DemoVideo = "demo-1.mp4";

        private readonly AppDbContext _context;
        private readonly IFileService _fileService;

        public EpisodeService(AppDbContext context, IFileService fileService)
        {
            _context = context;
            _fileService = fileService;
        }

        public async Task<List<SeasonVM>> GetListAsync(int animeId, string? userId)
        {
            var seasons = await _context.Seasons
                .Where(x => x.AnimeId == animeId)
                .OrderBy(x => x.SeasonNumber)
                .Select(x => new SeasonVM
                {
                    Id = x.Id,
                    SeasonNumber = x.SeasonNumber,
                    Title = x.Title,
                    Episodes = x.Episodes
                        .OrderBy(e => e.EpisodeNumber)
                        .Select(e => new EpisodeVM
                        {
                            Id = e.Id,
                            EpisodeNumber = e.EpisodeNumber,
                            SeasonNumber = e.Season.SeasonNumber,
                            Title = e.Title,
                            ThumbnailUrl = e.ThumbnailUrl ?? e.Season.Anime.BannerUrl ?? e.Season.Anime.PosterUrl,
                            DurationSeconds = e.DurationSeconds,
                            ViewCount = e.ViewCount,
                            IsPremium = e.IsPremium,
                            CanPreview = !e.IsPremium && !e.VideoUrl.StartsWith("demo-"),
                            CreatedAt = e.CreatedAt,
                            AnimeId = e.Season.AnimeId,
                            AnimeTitle = e.Season.Anime.Title,
                            Color = e.Season.Anime.Color
                        }).ToList()
                })
                .ToListAsync();

            if (userId == null)
                return seasons;

            var histories = await _context.WatchHistories
                .Where(x => x.AppUserId == userId && x.Episode.Season.AnimeId == animeId)
                .ToDictionaryAsync(x => x.EpisodeId);

            foreach (var episode in seasons.SelectMany(x => x.Episodes))
            {
                if (histories.TryGetValue(episode.Id, out var history))
                {
                    episode.Position = history.Position;
                    episode.IsFinished = history.IsFinished;
                }
            }

            return seasons;
        }

        public async Task<List<CalendarDayVM>> GetCalendarAsync()
        {
            var startDate = DateTime.UtcNow.Date.AddDays(-6);

            var episodes = await _context.Episodes
                .Where(x => x.CreatedAt >= startDate)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new EpisodeVM
                {
                    Id = x.Id,
                    EpisodeNumber = x.EpisodeNumber,
                    SeasonNumber = x.Season.SeasonNumber,
                    Title = x.Title,
                    ThumbnailUrl = x.ThumbnailUrl ?? x.Season.Anime.BannerUrl ?? x.Season.Anime.PosterUrl,
                    DurationSeconds = x.DurationSeconds,
                    IsPremium = x.IsPremium,
                    CreatedAt = x.CreatedAt,
                    AnimeId = x.Season.AnimeId,
                    AnimeTitle = x.Season.Anime.Title,
                    Color = x.Season.Anime.Color
                })
                .ToListAsync();

            return episodes
                .GroupBy(x => x.CreatedAt.Date)
                .Select(x => new CalendarDayVM { Date = x.Key, Episodes = x.ToList() })
                .ToList();
        }

        public async Task<AnimeSeasonsVM?> GetSeasonsAsync(int animeId)
        {
            var vm = await _context.Animes
                .Where(x => x.Id == animeId)
                .Select(x => new AnimeSeasonsVM
                {
                    AnimeId = x.Id,
                    AnimeTitle = x.Title,
                    PosterUrl = x.PosterUrl
                })
                .FirstOrDefaultAsync();

            if (vm == null)
                return null;

            vm.Seasons = await GetListAsync(animeId, null);
            vm.NewSeason.AnimeId = animeId;
            vm.NewSeason.SeasonNumber = vm.Seasons.Count == 0 ? 1 : vm.Seasons.Max(x => x.SeasonNumber) + 1;

            return vm;
        }

        public async Task<Result> CreateSeasonAsync(SeasonFormVM vm)
        {
            if (!await _context.Animes.AnyAsync(x => x.Id == vm.AnimeId))
                return Result.Fail("Anime tapılmadı");

            if (await _context.Seasons.AnyAsync(x => x.AnimeId == vm.AnimeId && x.SeasonNumber == vm.SeasonNumber))
                return Result.Fail($"{vm.SeasonNumber}. sezon artıq var");

            await _context.Seasons.AddAsync(new Season
            {
                AnimeId = vm.AnimeId,
                SeasonNumber = vm.SeasonNumber,
                Title = string.IsNullOrWhiteSpace(vm.Title) ? null : vm.Title.Trim()
            });
            await _context.SaveChangesAsync();

            return Result.Ok($"{vm.SeasonNumber}. sezon əlavə olundu");
        }

        public async Task<Result> DeleteSeasonAsync(int id)
        {
            var season = await _context.Seasons.Include(x => x.Episodes).FirstOrDefaultAsync(x => x.Id == id);
            if (season == null)
                return Result.Fail("Sezon tapılmadı");

            season.IsDeleted = true;

            foreach (var episode in season.Episodes)
                episode.IsDeleted = true;

            await _context.SaveChangesAsync();
            return Result.Ok($"{season.SeasonNumber}. sezon silindi");
        }

        public async Task<EpisodeFormVM?> GetForCreateAsync(int seasonId)
        {
            return await _context.Seasons
                .Where(x => x.Id == seasonId)
                .Select(x => new EpisodeFormVM
                {
                    SeasonId = x.Id,
                    SeasonNumber = x.SeasonNumber,
                    AnimeId = x.AnimeId,
                    AnimeTitle = x.Anime.Title,
                    EpisodeNumber = (x.Episodes.Max(e => (int?)e.EpisodeNumber) ?? 0) + 1
                })
                .FirstOrDefaultAsync();
        }

        public async Task<EpisodeFormVM?> GetForUpdateAsync(int id)
        {
            return await _context.Episodes
                .Where(x => x.Id == id)
                .Select(x => new EpisodeFormVM
                {
                    Id = x.Id,
                    SeasonId = x.SeasonId,
                    SeasonNumber = x.Season.SeasonNumber,
                    AnimeId = x.Season.AnimeId,
                    AnimeTitle = x.Season.Anime.Title,
                    EpisodeNumber = x.EpisodeNumber,
                    Title = x.Title,
                    IsPremium = x.IsPremium,
                    YouTubeId = x.YouTubeId,
                    DurationSeconds = x.DurationSeconds,
                    ThumbnailUrl = x.ThumbnailUrl
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Result> CreateAsync(EpisodeFormVM vm)
        {
            if (vm.Video == null && vm.YouTubeId == null)
                return Result.Fail("Video faylı seç və ya YouTube kodunu yaz");

            if (!await _context.Seasons.AnyAsync(x => x.Id == vm.SeasonId))
                return Result.Fail("Sezon tapılmadı");

            var error = await CheckFormAsync(vm);
            if (error != null)
                return Result.Fail(error);

            var episode = new Episode
            {
                SeasonId = vm.SeasonId,
                EpisodeNumber = vm.EpisodeNumber,
                Title = vm.Title.Trim(),
                IsPremium = vm.IsPremium,
                DurationSeconds = vm.DurationSeconds,
                YouTubeId = vm.YouTubeId,
                VideoUrl = vm.Video == null ? DemoVideo : await _fileService.SaveVideoAsync(vm.Video)
            };

            if (vm.Thumbnail != null)
                episode.ThumbnailUrl = await _fileService.SaveImageAsync(vm.Thumbnail, "thumbnails");

            await _context.Episodes.AddAsync(episode);
            await _context.SaveChangesAsync();

            return Result.Ok($"{episode.EpisodeNumber}. bölüm yükləndi");
        }

        public async Task<Result> UpdateAsync(EpisodeFormVM vm)
        {
            var episode = await _context.Episodes.FirstOrDefaultAsync(x => x.Id == vm.Id);
            if (episode == null)
                return Result.Fail("Bölüm tapılmadı");

            vm.SeasonId = episode.SeasonId;

            var error = await CheckFormAsync(vm);
            if (error != null)
                return Result.Fail(error);

            if (vm.Video != null)
            {
                var oldVideo = episode.VideoUrl;
                episode.VideoUrl = await _fileService.SaveVideoAsync(vm.Video);
                episode.DurationSeconds = vm.DurationSeconds;
                _fileService.DeleteVideo(oldVideo);
            }

            if (vm.Thumbnail != null)
            {
                var oldThumbnail = episode.ThumbnailUrl;
                episode.ThumbnailUrl = await _fileService.SaveImageAsync(vm.Thumbnail, "thumbnails");
                _fileService.DeleteImage(oldThumbnail);
            }

            episode.EpisodeNumber = vm.EpisodeNumber;
            episode.Title = vm.Title.Trim();
            episode.IsPremium = vm.IsPremium;
            episode.YouTubeId = vm.YouTubeId;
            await _context.SaveChangesAsync();

            return Result.Ok($"{episode.EpisodeNumber}. bölüm yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var episode = await _context.Episodes.FirstOrDefaultAsync(x => x.Id == id);
            if (episode == null)
                return Result.Fail("Bölüm tapılmadı");

            episode.IsDeleted = true;
            await _context.SaveChangesAsync();

            return Result.Ok($"{episode.EpisodeNumber}. bölüm silindi");
        }

        private async Task<string?> CheckFormAsync(EpisodeFormVM vm)
        {
            if (await _context.Episodes.AnyAsync(x => x.SeasonId == vm.SeasonId && x.EpisodeNumber == vm.EpisodeNumber && x.Id != vm.Id))
                return $"Bu sezonda {vm.EpisodeNumber}. bölüm artıq var";

            if (vm.Video != null)
            {
                var error = await _fileService.CheckVideoAsync(vm.Video);
                if (error != null)
                    return error;
            }

            if (vm.Thumbnail != null)
            {
                var error = await _fileService.CheckImageAsync(vm.Thumbnail);
                if (error != null)
                    return error;
            }

            return null;
        }
    }
}
