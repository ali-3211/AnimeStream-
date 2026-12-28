using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.CommonDtos;
using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AutoMapper;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class AnimeService : IAnimeService
    {
        private const string AniListUrl = "https://s4.anilist.co/";
        private const int CatalogPageSize = 18;
        private const int ListPageSize = 10;

        private readonly IAnimeRepositories _animeRepository;
        private readonly IGenreRepositories _genreRepository;
        private readonly IStudioRepositories _studioRepository;
        private readonly IFavoriteRepositories _favoriteRepository;
        private readonly IWatchHistoryRepositories _watchHistoryRepository;
        private readonly IGenreService _genreService;
        private readonly IEpisodeService _episodeService;
        private readonly IFileService _fileService;
        private readonly IMapper _mapper;

        public AnimeService(
            IAnimeRepositories animeRepository,
            IGenreRepositories genreRepository,
            IStudioRepositories studioRepository,
            IFavoriteRepositories favoriteRepository,
            IWatchHistoryRepositories watchHistoryRepository,
            IGenreService genreService,
            IEpisodeService episodeService,
            IFileService fileService,
            IMapper mapper)
        {
            _animeRepository = animeRepository;
            _genreRepository = genreRepository;
            _studioRepository = studioRepository;
            _favoriteRepository = favoriteRepository;
            _watchHistoryRepository = watchHistoryRepository;
            _genreService = genreService;
            _episodeService = episodeService;
            _fileService = fileService;
            _mapper = mapper;
        }

        public async Task<AnimeCatalogDto> GetCatalogAsync(AnimeFilterDto filter)
        {
            var query = _animeRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var search = filter.Search.Trim();
                query = query.Where(x => x.Title.Contains(search) || x.Studio.Name.Contains(search));
            }

            if (filter.GenreId != null)
                query = query.Where(x => x.AnimeGenres.Any(g => g.GenreId == filter.GenreId));

            if (filter.Status != null)
                query = query.Where(x => x.Status == filter.Status);

            var count = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)CatalogPageSize));
            filter.Page = Math.Clamp(filter.Page, 1, totalPages);

            switch (filter.Sort)
            {
                case "popular":
                    query = query.OrderByDescending(x => x.ViewCount).ThenBy(x => x.Id);
                    break;
                case "rating":
                    query = query.OrderByDescending(x => x.Rating).ThenBy(x => x.Id);
                    break;
                case "name":
                    query = query.OrderBy(x => x.Title).ThenBy(x => x.Id);
                    break;
                default:
                    query = query.OrderByDescending(x => x.CreatedAt).ThenByDescending(x => x.Id);
                    break;
            }

            query = query
                .Skip((filter.Page - 1) * CatalogPageSize)
                .Take(CatalogPageSize);

            return new AnimeCatalogDto
            {
                Filter = filter,
                Genres = await _genreService.GetAllAsync(),
                Animes = new PaginatedDto<AnimeCardDto>
                {
                    Items = await _mapper.ProjectTo<AnimeCardDto>(query).ToListAsync(),
                    Page = filter.Page,
                    TotalPages = totalPages,
                    TotalCount = count
                }
            };
        }

        public async Task<AnimeDetailsDto?> GetDetailsAsync(int id, string? userId)
        {
            var anime = await _animeRepository.GetAsync(x => x.Id == id, "Studio", "AnimeGenres.Genre", "Seasons.Episodes");
            if (anime == null)
                return null;

            var dto = new AnimeDetailsDto
            {
                Anime = _mapper.Map<AnimeCardDto>(anime),
                StudioName = anime.Studio.Name,
                FavoriteCount = await _favoriteRepository.CountAsync(x => x.AnimeId == id),
                Seasons = await _episodeService.GetListAsync(id, userId)
            };

            if (userId != null)
            {
                dto.IsFavorite = await _favoriteRepository.AnyAsync(x => x.AnimeId == id && x.AppUserId == userId);

                var history = await _watchHistoryRepository
                    .GetAll(x => x.AppUserId == userId && x.Episode.Season.AnimeId == id && !x.IsFinished)
                    .OrderByDescending(x => x.UpdatedAt)
                    .FirstOrDefaultAsync();

                dto.ContinueEpisodeId = history?.EpisodeId;
            }

            var genreIds = anime.AnimeGenres.Select(x => x.GenreId).ToList();
            var similar = _animeRepository.GetAll(x => x.Id != id && x.AnimeGenres.Any(g => genreIds.Contains(g.GenreId)))
                .OrderByDescending(x => x.AnimeGenres.Count(g => genreIds.Contains(g.GenreId)))
                .ThenByDescending(x => x.Rating)
                .Take(6);

            dto.Similar = await _mapper.ProjectTo<AnimeCardDto>(similar).ToListAsync();

            return dto;
        }

        public async Task<List<AnimeSearchDto>> SearchAsync(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return new List<AnimeSearchDto>();

            search = search.Trim();

            var animes = await _animeRepository.GetAll(x => x.Title.Contains(search))
                .OrderByDescending(x => x.ViewCount)
                .Take(5)
                .ToListAsync();

            return _mapper.Map<List<AnimeSearchDto>>(animes);
        }

        public async Task<AnimeCardDto?> GetRandomAsync(int? exceptId)
        {
            var ids = await _animeRepository.GetAll(x => x.Id != exceptId && x.Seasons.Any(s => s.Episodes.Any()))
                .Select(x => x.Id)
                .ToListAsync();

            if (ids.Count == 0)
                return null;

            var id = ids[new Random().Next(ids.Count)];
            return await _mapper.ProjectTo<AnimeCardDto>(_animeRepository.GetAll(x => x.Id == id)).FirstOrDefaultAsync();
        }

        public async Task<List<string>> GetWallAsync()
        {
            return await _animeRepository.GetAll()
                .OrderByDescending(x => x.ViewCount)
                .Take(24)
                .Select(x => x.PosterUrl)
                .ToListAsync();
        }

        public async Task<PaginatedDto<AnimeListDto>> GetListAsync(string? search, int page)
        {
            var query = _animeRepository.GetAll();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.Title.Contains(search));
            }

            var count = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)ListPageSize));
            page = Math.Clamp(page, 1, totalPages);

            query = query
                .OrderByDescending(x => x.CreatedAt)
                .ThenByDescending(x => x.Id)
                .Skip((page - 1) * ListPageSize)
                .Take(ListPageSize);

            return new PaginatedDto<AnimeListDto>
            {
                Items = await _mapper.ProjectTo<AnimeListDto>(query).ToListAsync(),
                Page = page,
                TotalPages = totalPages,
                TotalCount = count
            };
        }

        public async Task<AnimeFormDto?> GetForUpdateAsync(int id)
        {
            var anime = await _animeRepository.GetAsync(x => x.Id == id, "AnimeGenres");
            return _mapper.Map<AnimeFormDto?>(anime);
        }

        public async Task<Result> CreateAsync(AnimeFormDto dto)
        {
            if (dto.Poster == null && !IsAniListImage(dto.PosterUrl))
                return Result.Fail("Poster şəkli seç");

            var error = await CheckFormAsync(dto);
            if (error != null)
                return Result.Fail(error);

            var anime = _mapper.Map<Anime>(dto);

            if (dto.Poster != null)
                anime.PosterUrl = await _fileService.SaveImageAsync(dto.Poster, "posters");
            else
                anime.PosterUrl = dto.PosterUrl!;

            if (dto.Banner != null)
                anime.BannerUrl = await _fileService.SaveImageAsync(dto.Banner, "banners");
            else if (IsAniListImage(dto.BannerUrl))
                anime.BannerUrl = dto.BannerUrl;

            ChangeGenres(anime, dto.GenreIds);

            await _animeRepository.AddAsync(anime);
            await _animeRepository.SaveAsync();
            dto.Id = anime.Id;

            return Result.Ok($"\"{anime.Title}\" əlavə olundu");
        }

        public async Task<Result> UpdateAsync(AnimeFormDto dto)
        {
            var anime = await _animeRepository.GetAsync(x => x.Id == dto.Id, "AnimeGenres");
            if (anime == null)
                return Result.Fail("Anime tapılmadı");

            var error = await CheckFormAsync(dto);
            if (error != null)
                return Result.Fail(error);

            if (dto.Poster != null)
            {
                var oldPoster = anime.PosterUrl;
                anime.PosterUrl = await _fileService.SaveImageAsync(dto.Poster, "posters");
                _fileService.DeleteImage(oldPoster);
            }

            if (dto.Banner != null)
            {
                var oldBanner = anime.BannerUrl;
                anime.BannerUrl = await _fileService.SaveImageAsync(dto.Banner, "banners");
                _fileService.DeleteImage(oldBanner);
            }

            _mapper.Map(dto, anime);
            ChangeGenres(anime, dto.GenreIds);
            await _animeRepository.SaveAsync();

            return Result.Ok($"\"{anime.Title}\" yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var anime = await _animeRepository.GetAsync(x => x.Id == id, "Seasons.Episodes");
            if (anime == null)
                return Result.Fail("Anime tapılmadı");

            foreach (var season in anime.Seasons)
            {
                season.IsDeleted = true;

                foreach (var episode in season.Episodes)
                    episode.IsDeleted = true;
            }

            _animeRepository.Delete(anime);
            await _animeRepository.SaveAsync();

            return Result.Ok($"\"{anime.Title}\" silindi");
        }

        private static bool IsAniListImage(string? url)
        {
            return url != null && url.StartsWith(AniListUrl) && url.Length <= 300;
        }

        private async Task<string?> CheckFormAsync(AnimeFormDto dto)
        {
            if (!await _studioRepository.AnyAsync(x => x.Id == dto.StudioId))
                return "Belə studiya yoxdur";

            dto.GenreIds = dto.GenreIds.Distinct().ToList();
            if (await _genreRepository.CountAsync(x => dto.GenreIds.Contains(x.Id)) != dto.GenreIds.Count)
                return "Belə janr yoxdur";

            if (dto.Poster != null)
            {
                var error = await _fileService.CheckImageAsync(dto.Poster);
                if (error != null)
                    return "Poster: " + error;
            }

            if (dto.Banner != null)
            {
                var error = await _fileService.CheckImageAsync(dto.Banner);
                if (error != null)
                    return "Banner: " + error;
            }

            return null;
        }

        private static void ChangeGenres(Anime anime, List<int> genreIds)
        {
            var deletedGenres = anime.AnimeGenres.Where(x => !genreIds.Contains(x.GenreId)).ToList();
            foreach (var item in deletedGenres)
                anime.AnimeGenres.Remove(item);

            foreach (var genreId in genreIds)
            {
                if (!anime.AnimeGenres.Any(x => x.GenreId == genreId))
                    anime.AnimeGenres.Add(new AnimeGenre { GenreId = genreId });
            }
        }
    }
}
