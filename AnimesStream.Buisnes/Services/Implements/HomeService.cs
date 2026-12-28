using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using AnimeStream.Buisnes.DTOs.HomeDtos;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class HomeService : IHomeService
    {
        private readonly IAnimeRepositories _animeRepository;
        private readonly IEpisodeRepositories _episodeRepository;
        private readonly IGenreRepositories _genreRepository;
        private readonly IWatchHistoryRepositories _watchHistoryRepository;
        private readonly IUserService _userService;
        private readonly IMapper _mapper;

        public HomeService(
            IAnimeRepositories animeRepository,
            IEpisodeRepositories episodeRepository,
            IGenreRepositories genreRepository,
            IWatchHistoryRepositories watchHistoryRepository,
            IUserService userService,
            IMapper mapper)
        {
            _animeRepository = animeRepository;
            _episodeRepository = episodeRepository;
            _genreRepository = genreRepository;
            _watchHistoryRepository = watchHistoryRepository;
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<HomeDto> GetAsync(string? userId)
        {
            var featured = _animeRepository.GetAll(x => x.IsFeatured && x.BannerUrl != null)
                .OrderByDescending(x => x.CreatedAt)
                .Take(7);

            var popular = _animeRepository.GetAll()
                .OrderByDescending(x => x.ViewCount)
                .ThenByDescending(x => x.Rating)
                .Take(10);

            var newAnimes = _animeRepository.GetAll()
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(12);

            return new HomeDto
            {
                Featured = await GetCardsAsync(featured),
                Popular = await GetCardsAsync(popular),
                NewAnimes = await GetCardsAsync(newAnimes),
                NewEpisodes = await GetNewEpisodesAsync(),
                GenreRows = await GetGenreRowsAsync(),
                Continue = await GetContinueAsync(userId),
                IsPremium = await _userService.IsPremiumAsync(userId)
            };
        }

        private async Task<List<AnimeCardDto>> GetCardsAsync(IQueryable<Anime> animes)
        {
            return await _mapper.ProjectTo<AnimeCardDto>(animes).ToListAsync();
        }

        private async Task<List<EpisodeDto>> GetNewEpisodesAsync()
        {
            var episodes = _episodeRepository.GetAll(x => !x.Season.Anime.Seasons.Any(s => s.Episodes.Any(e => e.Id > x.Id)))
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Take(8);

            return await _mapper.ProjectTo<EpisodeDto>(episodes).ToListAsync();
        }

        private async Task<List<GenreRowDto>> GetGenreRowsAsync()
        {
            var genres = _genreRepository.GetAll(x => x.AnimeGenres.Count >= 4)
                .OrderByDescending(x => x.AnimeGenres.Count)
                .ThenBy(x => x.Name)
                .Take(4);

            var rows = await _mapper.ProjectTo<GenreRowDto>(genres).ToListAsync();

            foreach (var row in rows)
            {
                var animes = _animeRepository.GetAll(x => x.AnimeGenres.Any(g => g.GenreId == row.Id))
                    .OrderByDescending(x => x.Rating)
                    .ThenBy(x => x.Id)
                    .Take(12);

                row.Animes = await GetCardsAsync(animes);
            }

            return rows;
        }

        private async Task<List<EpisodeDto>> GetContinueAsync(string? userId)
        {
            var result = new List<EpisodeDto>();

            if (userId == null)
                return result;

            var histories = await _watchHistoryRepository
                .GetAll(x => x.AppUserId == userId && !x.IsFinished && x.Position > 0)
                .Include(x => x.Episode.Season.Anime)
                .OrderByDescending(x => x.UpdatedAt)
                .Take(4)
                .ToListAsync();

            foreach (var history in histories)
            {
                var episode = _mapper.Map<EpisodeDto>(history.Episode);
                episode.Position = history.Position;
                result.Add(episode);
            }

            return result;
        }
    }
}
