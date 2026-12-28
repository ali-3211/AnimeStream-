using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using AnimeStream.Buisnes.DTOs.SeasonDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class EpisodeService : IEpisodeService
    {
        private const string DemoVideo = "demo-1.mp4";

        private readonly IEpisodeRepositories _episodeRepository;
        private readonly ISeasonRepositories _seasonRepository;
        private readonly IAnimeRepositories _animeRepository;
        private readonly IWatchHistoryRepositories _watchHistoryRepository;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public EpisodeService(
            IEpisodeRepositories episodeRepository,
            ISeasonRepositories seasonRepository,
            IAnimeRepositories animeRepository,
            IWatchHistoryRepositories watchHistoryRepository,
            IFileService fileService,
            IMapper mapper)
        {
            _episodeRepository = episodeRepository;
            _seasonRepository = seasonRepository;
            _animeRepository = animeRepository;
            _watchHistoryRepository = watchHistoryRepository;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<List<SeasonDto>> GetListAsync(int animeId, string? userId)
        {
            var query = _seasonRepository.GetAll(x => x.AnimeId == animeId).OrderBy(x => x.SeasonNumber);
            var seasons = await _mapper.ProjectTo<SeasonDto>(query).ToListAsync();

            if (userId == null)
                return seasons;

            var histories = await _watchHistoryRepository
                .GetAll(x => x.AppUserId == userId && x.Episode.Season.AnimeId == animeId)
                .ToListAsync();

            foreach (var season in seasons)
            {
                foreach (var episode in season.Episodes)
                {
                    var history = histories.FirstOrDefault(x => x.EpisodeId == episode.Id);
                    if (history == null)
                        continue;

                    episode.Position = history.Position;
                    episode.IsFinished = history.IsFinished;
                }
            }

            return seasons;
        }

        public async Task<List<CalendarDayDto>> GetCalendarAsync()
        {
            var startDate = DateTime.UtcNow.Date.AddDays(-6);
            var query = _episodeRepository.GetAll(x => x.CreatedAt >= startDate).OrderByDescending(x => x.CreatedAt);
            var episodes = await _mapper.ProjectTo<EpisodeDto>(query).ToListAsync();

            return episodes
                .GroupBy(x => x.CreatedAt.Date)
                .Select(x => new CalendarDayDto { Date = x.Key, Episodes = x.ToList() })
                .ToList();
        }

        public async Task<AnimeSeasonsDto?> GetSeasonsAsync(int animeId)
        {
            var anime = await _animeRepository.GetAsync(x => x.Id == animeId);
            if (anime == null)
                return null;

            var dto = _mapper.Map<AnimeSeasonsDto>(anime);
            dto.Seasons = await GetListAsync(animeId, null);
            dto.NewSeason.AnimeId = animeId;

            if (dto.Seasons.Count > 0)
                dto.NewSeason.SeasonNumber = dto.Seasons.Max(x => x.SeasonNumber) + 1;

            return dto;
        }

        public async Task<Result> CreateSeasonAsync(SeasonFormDto dto)
        {
            if (!await _animeRepository.AnyAsync(x => x.Id == dto.AnimeId))
                return Result.Fail("Anime tapılmadı");

            if (await _seasonRepository.AnyAsync(x => x.AnimeId == dto.AnimeId && x.SeasonNumber == dto.SeasonNumber))
                return Result.Fail($"{dto.SeasonNumber}. sezon artıq var");

            await _seasonRepository.AddAsync(_mapper.Map<Season>(dto));
            await _seasonRepository.SaveAsync();

            return Result.Ok($"{dto.SeasonNumber}. sezon əlavə olundu");
        }

        public async Task<Result> DeleteSeasonAsync(int id)
        {
            var season = await _seasonRepository.GetAsync(x => x.Id == id, "Episodes");
            if (season == null)
                return Result.Fail("Sezon tapılmadı");

            foreach (var episode in season.Episodes)
                _episodeRepository.Delete(episode);

            _seasonRepository.Delete(season);
            await _seasonRepository.SaveAsync();

            return Result.Ok($"{season.SeasonNumber}. sezon silindi");
        }

        public async Task<EpisodeFormDto?> GetForCreateAsync(int seasonId)
        {
            var season = await _seasonRepository.GetAsync(x => x.Id == seasonId, "Anime", "Episodes");
            if (season == null)
                return null;

            var dto = new EpisodeFormDto
            {
                SeasonId = season.Id,
                SeasonNumber = season.SeasonNumber,
                AnimeId = season.AnimeId,
                AnimeTitle = season.Anime.Title
            };

            if (season.Episodes.Count > 0)
                dto.EpisodeNumber = season.Episodes.Max(x => x.EpisodeNumber) + 1;

            return dto;
        }

        public async Task<EpisodeFormDto?> GetForUpdateAsync(int id)
        {
            var episode = await _episodeRepository.GetAsync(x => x.Id == id, "Season.Anime");
            return _mapper.Map<EpisodeFormDto?>(episode);
        }

        public async Task<Result> CreateAsync(EpisodeFormDto dto)
        {
            if (dto.Video == null && dto.YouTubeId == null)
                return Result.Fail("Video faylı seç və ya YouTube kodunu yaz");

            if (!await _seasonRepository.AnyAsync(x => x.Id == dto.SeasonId))
                return Result.Fail("Sezon tapılmadı");

            var error = await CheckFormAsync(dto);
            if (error != null)
                return Result.Fail(error);

            var episode = _mapper.Map<Episode>(dto);

            if (dto.Video != null)
                episode.VideoUrl = await _fileService.SaveVideoAsync(dto.Video);
            else
                episode.VideoUrl = DemoVideo;

            if (dto.Thumbnail != null)
                episode.ThumbnailUrl = await _fileService.SaveImageAsync(dto.Thumbnail, "thumbnails");

            await _episodeRepository.AddAsync(episode);
            await _episodeRepository.SaveAsync();

            return Result.Ok($"{episode.EpisodeNumber}. bölüm yükləndi");
        }

        public async Task<Result> UpdateAsync(EpisodeFormDto dto)
        {
            var episode = await _episodeRepository.GetAsync(x => x.Id == dto.Id);
            if (episode == null)
                return Result.Fail("Bölüm tapılmadı");

            dto.SeasonId = episode.SeasonId;

            var error = await CheckFormAsync(dto);
            if (error != null)
                return Result.Fail(error);

            if (dto.Video != null)
            {
                var oldVideo = episode.VideoUrl;
                episode.VideoUrl = await _fileService.SaveVideoAsync(dto.Video);
                _fileService.DeleteVideo(oldVideo);
            }
            else
            {
                dto.DurationSeconds = episode.DurationSeconds;
            }

            if (dto.Thumbnail != null)
            {
                var oldThumbnail = episode.ThumbnailUrl;
                episode.ThumbnailUrl = await _fileService.SaveImageAsync(dto.Thumbnail, "thumbnails");
                _fileService.DeleteImage(oldThumbnail);
            }

            _mapper.Map(dto, episode);
            await _episodeRepository.SaveAsync();

            return Result.Ok($"{episode.EpisodeNumber}. bölüm yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var episode = await _episodeRepository.GetAsync(x => x.Id == id);
            if (episode == null)
                return Result.Fail("Bölüm tapılmadı");

            _episodeRepository.Delete(episode);
            await _episodeRepository.SaveAsync();

            return Result.Ok($"{episode.EpisodeNumber}. bölüm silindi");
        }

        private async Task<string?> CheckFormAsync(EpisodeFormDto dto)
        {
            if (await _episodeRepository.AnyAsync(x => x.SeasonId == dto.SeasonId && x.EpisodeNumber == dto.EpisodeNumber && x.Id != dto.Id))
                return $"Bu sezonda {dto.EpisodeNumber}. bölüm artıq var";

            if (dto.Video != null)
            {
                var error = await _fileService.CheckVideoAsync(dto.Video);
                if (error != null)
                    return error;
            }

            if (dto.Thumbnail != null)
            {
                var error = await _fileService.CheckImageAsync(dto.Thumbnail);
                if (error != null)
                    return error;
            }

            return null;
        }
    }
}
