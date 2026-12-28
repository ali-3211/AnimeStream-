using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using AnimeStream.Buisnes.DTOs.WatchDtos;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class WatchService : IWatchService
    {
        private readonly IEpisodeRepositories _episodeRepository;
        private readonly IEpisodeLikeRepositories _episodeLikeRepository;
        private readonly IWatchHistoryRepositories _watchHistoryRepository;
        private readonly IUserService _userService;
        private readonly ICommentService _commentService;
        private readonly IEpisodeService _episodeService;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public WatchService(
            IEpisodeRepositories episodeRepository,
            IEpisodeLikeRepositories episodeLikeRepository,
            IWatchHistoryRepositories watchHistoryRepository,
            IUserService userService,
            ICommentService commentService,
            IEpisodeService episodeService,
            IFileService fileService,
            IMapper mapper)
        {
            _episodeRepository = episodeRepository;
            _episodeLikeRepository = episodeLikeRepository;
            _watchHistoryRepository = watchHistoryRepository;
            _userService = userService;
            _commentService = commentService;
            _episodeService = episodeService;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<WatchDto?> GetAsync(int episodeId, string? userId, bool isAdmin)
        {
            var episode = await _episodeRepository.GetAsync(x => x.Id == episodeId, "Season.Anime");
            if (episode == null)
                return null;

            var anime = episode.Season.Anime;
            var dto = new WatchDto
            {
                Episode = _mapper.Map<EpisodeDto>(episode),
                PosterUrl = anime.PosterUrl,
                BannerUrl = anime.BannerUrl,
                SeasonTitle = episode.Season.Title,
                CanWatch = await CheckAccessAsync(episode.IsPremium, userId, isAdmin),
                LikeCount = await GetLikeCountAsync(episodeId),
                IsLiked = await _episodeLikeRepository.AnyAsync(x => x.EpisodeId == episodeId && x.AppUserId == userId),
                Seasons = await _episodeService.GetListAsync(anime.Id, userId),
                Comments = await _commentService.GetAllAsync(episodeId, userId, isAdmin)
            };

            if (episode.VideoUrl.StartsWith("demo-"))
                dto.TrailerId = episode.YouTubeId ?? anime.TrailerId;

            dto.CommentCount = dto.Comments.Count + dto.Comments.Sum(x => x.Replies.Count);

            var episodes = dto.Seasons.SelectMany(x => x.Episodes).ToList();
            var index = episodes.FindIndex(x => x.Id == episodeId);

            if (index > 0)
                dto.PreviousEpisodeId = episodes[index - 1].Id;

            if (index < episodes.Count - 1)
                dto.NextEpisode = episodes[index + 1];

            if (!episodes[index].IsFinished)
                dto.Episode.Position = episodes[index].Position;

            return dto;
        }

        public async Task<string?> GetVideoPathAsync(int episodeId)
        {
            var episode = await _episodeRepository.GetAsync(x => x.Id == episodeId);
            if (episode == null)
                return null;

            var path = _fileService.GetVideoPath(episode.VideoUrl);
            return File.Exists(path) ? path : null;
        }

        public async Task<bool> CanWatchAsync(int episodeId, string? userId, bool isAdmin)
        {
            var isPremium = await _episodeRepository.AnyAsync(x => x.Id == episodeId && x.IsPremium);
            return await CheckAccessAsync(isPremium, userId, isAdmin);
        }

        public async Task AddViewAsync(int episodeId)
        {
            var episode = await _episodeRepository.GetAsync(x => x.Id == episodeId, "Season.Anime");
            if (episode == null)
                return;

            episode.ViewCount++;
            episode.Season.Anime.ViewCount++;
            await _episodeRepository.SaveAsync();
        }

        public async Task<bool> ExistsAsync(int episodeId)
        {
            return await _episodeRepository.AnyAsync(x => x.Id == episodeId);
        }

        public async Task<bool> ToggleLikeAsync(int episodeId, string userId)
        {
            var like = await _episodeLikeRepository.GetAsync(x => x.EpisodeId == episodeId && x.AppUserId == userId);

            if (like == null)
                await _episodeLikeRepository.AddAsync(new EpisodeLike { EpisodeId = episodeId, AppUserId = userId });
            else
                _episodeLikeRepository.Delete(like);

            try
            {
                await _episodeLikeRepository.SaveAsync();
            }
            catch (DbUpdateException)
            {
                return like == null;
            }

            return like == null;
        }

        public async Task<int> GetLikeCountAsync(int episodeId)
        {
            return await _episodeLikeRepository.CountAsync(x => x.EpisodeId == episodeId);
        }

        public async Task SaveProgressAsync(int episodeId, string userId, int position, int duration)
        {
            if (position < 0 || duration <= 0)
                return;

            var history = await _watchHistoryRepository.GetAsync(x => x.EpisodeId == episodeId && x.AppUserId == userId);

            if (history == null)
            {
                history = new WatchHistory { EpisodeId = episodeId, AppUserId = userId };
                await _watchHistoryRepository.AddAsync(history);
            }

            history.Position = Math.Min(position, duration);
            history.IsFinished = history.Position >= duration * 0.92;
            history.UpdatedAt = DateTime.UtcNow;

            try
            {
                await _watchHistoryRepository.SaveAsync();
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
