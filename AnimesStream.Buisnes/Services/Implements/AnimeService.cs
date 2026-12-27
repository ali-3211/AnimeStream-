using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;
using AnimeStream.Buisnes.ViewModels.HomeVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class AnimeService : IAnimeService
    {
        private const string AniListUrl = "https://s4.anilist.co/";
        private const int CatalogPageSize = 18;
        private const int ListPageSize = 10;

        private readonly AppDbContext _context;
        private readonly IFileService _fileService;
        private readonly IUserService _userService;
        private readonly IGenreService _genreService;
        private readonly IEpisodeService _episodeService;

        private static readonly Expression<Func<Anime, AnimeCardVM>> ToCard = x => new AnimeCardVM
        {
            Id = x.Id,
            Title = x.Title,
            Description = x.Description,
            PosterUrl = x.PosterUrl,
            BannerUrl = x.BannerUrl,
            TrailerId = x.TrailerId,
            Color = x.Color,
            ReleaseYear = x.ReleaseYear,
            Rating = x.Rating,
            ViewCount = x.ViewCount,
            Status = x.Status,
            EpisodeCount = x.Seasons.SelectMany(s => s.Episodes).Count(),
            FirstEpisodeId = x.Seasons
                .SelectMany(s => s.Episodes)
                .OrderBy(e => e.Season.SeasonNumber)
                .ThenBy(e => e.EpisodeNumber)
                .Select(e => (int?)e.Id)
                .FirstOrDefault(),
            Genres = x.AnimeGenres.Select(g => g.Genre.Name).ToList()
        };

        private static readonly Expression<Func<Anime, AnimeListVM>> ToList = x => new AnimeListVM
        {
            Id = x.Id,
            Title = x.Title,
            PosterUrl = x.PosterUrl,
            StudioName = x.Studio.Name,
            Status = x.Status,
            ReleaseYear = x.ReleaseYear,
            EpisodeCount = x.Seasons.SelectMany(s => s.Episodes).Count(),
            ViewCount = x.ViewCount,
            IsFeatured = x.IsFeatured
        };

        public AnimeService(AppDbContext context, IFileService fileService, IUserService userService, IGenreService genreService, IEpisodeService episodeService)
        {
            _context = context;
            _fileService = fileService;
            _userService = userService;
            _genreService = genreService;
            _episodeService = episodeService;
        }

        public async Task<HomeVM> GetHomeAsync(string? userId)
        {
            var vm = new HomeVM
            {
                Featured = await _context.Animes
                    .Where(x => x.IsFeatured && x.BannerUrl != null)
                    .OrderByDescending(x => x.CreatedAt)
                    .Take(7)
                    .Select(ToCard)
                    .ToListAsync(),

                Popular = await _context.Animes
                    .OrderByDescending(x => x.ViewCount)
                    .ThenByDescending(x => x.Rating)
                    .Take(10)
                    .Select(ToCard)
                    .ToListAsync(),

                NewAnimes = await _context.Animes
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .Take(12)
                    .Select(ToCard)
                    .ToListAsync(),

                NewEpisodes = await _context.Episodes
                    .Where(x => !_context.Episodes.Any(e => e.Season.AnimeId == x.Season.AnimeId && e.Id > x.Id))
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .Take(8)
                    .Select(x => new EpisodeVM
                    {
                        Id = x.Id,
                        EpisodeNumber = x.EpisodeNumber,
                        SeasonNumber = x.Season.SeasonNumber,
                        Title = x.Title,
                        ThumbnailUrl = x.ThumbnailUrl ?? x.Season.Anime.BannerUrl ?? x.Season.Anime.PosterUrl,
                        DurationSeconds = x.DurationSeconds,
                        IsPremium = x.IsPremium,
                        CanPreview = !x.IsPremium && !x.VideoUrl.StartsWith("demo-"),
                        CreatedAt = x.CreatedAt,
                        AnimeId = x.Season.AnimeId,
                        AnimeTitle = x.Season.Anime.Title,
                        Color = x.Season.Anime.Color
                    })
                    .ToListAsync(),

                GenreRows = await GetGenreRowsAsync(),
                IsPremium = await _userService.IsPremiumAsync(userId)
            };

            if (userId != null)
            {
                vm.Continue = await _context.WatchHistories
                    .Where(x => x.AppUserId == userId && !x.IsFinished && x.Position > 0)
                    .OrderByDescending(x => x.UpdatedAt)
                    .Take(4)
                    .Select(x => new EpisodeVM
                    {
                        Id = x.EpisodeId,
                        EpisodeNumber = x.Episode.EpisodeNumber,
                        SeasonNumber = x.Episode.Season.SeasonNumber,
                        Title = x.Episode.Title,
                        ThumbnailUrl = x.Episode.ThumbnailUrl ?? x.Episode.Season.Anime.BannerUrl ?? x.Episode.Season.Anime.PosterUrl,
                        DurationSeconds = x.Episode.DurationSeconds,
                        IsPremium = x.Episode.IsPremium,
                        Position = x.Position,
                        AnimeId = x.Episode.Season.AnimeId,
                        AnimeTitle = x.Episode.Season.Anime.Title,
                        Color = x.Episode.Season.Anime.Color
                    })
                    .ToListAsync();
            }

            return vm;
        }

        public async Task<AnimeCatalogVM> GetCatalogAsync(AnimeFilterVM filter)
        {
            var query = _context.Animes.AsQueryable();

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

            return new AnimeCatalogVM
            {
                Filter = filter,
                Genres = await _genreService.GetAllAsync(),
                Animes = new PaginatedVM<AnimeCardVM>
                {
                    Items = await query
                        .Skip((filter.Page - 1) * CatalogPageSize)
                        .Take(CatalogPageSize)
                        .Select(ToCard)
                        .ToListAsync(),
                    Page = filter.Page,
                    TotalPages = totalPages,
                    TotalCount = count
                }
            };
        }

        public async Task<AnimeDetailsVM?> GetDetailsAsync(int id, string? userId)
        {
            var anime = await _context.Animes.Where(x => x.Id == id).Select(ToCard).FirstOrDefaultAsync();
            if (anime == null)
                return null;

            var vm = new AnimeDetailsVM
            {
                Anime = anime,
                StudioName = await _context.Animes.Where(x => x.Id == id).Select(x => x.Studio.Name).FirstAsync(),
                FavoriteCount = await _context.Favorites.CountAsync(x => x.AnimeId == id),
                IsFavorite = userId != null && await _context.Favorites.AnyAsync(x => x.AnimeId == id && x.AppUserId == userId),
                Seasons = await _episodeService.GetListAsync(id, userId)
            };

            if (userId != null)
            {
                vm.ContinueEpisodeId = await _context.WatchHistories
                    .Where(x => x.AppUserId == userId && x.Episode.Season.AnimeId == id && !x.IsFinished)
                    .OrderByDescending(x => x.UpdatedAt)
                    .Select(x => (int?)x.EpisodeId)
                    .FirstOrDefaultAsync();
            }

            var genreIds = await _context.AnimeGenres.Where(x => x.AnimeId == id).Select(x => x.GenreId).ToListAsync();

            vm.Similar = await _context.Animes
                .Where(x => x.Id != id && x.AnimeGenres.Any(g => genreIds.Contains(g.GenreId)))
                .OrderByDescending(x => x.AnimeGenres.Count(g => genreIds.Contains(g.GenreId)))
                .ThenByDescending(x => x.Rating)
                .Take(6)
                .Select(ToCard)
                .ToListAsync();

            return vm;
        }

        public async Task<List<AnimeSearchVM>> SearchAsync(string? search)
        {
            if (string.IsNullOrWhiteSpace(search))
                return new List<AnimeSearchVM>();

            search = search.Trim();

            return await _context.Animes
                .Where(x => x.Title.Contains(search))
                .OrderByDescending(x => x.ViewCount)
                .Take(5)
                .Select(x => new AnimeSearchVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    PosterUrl = x.PosterUrl,
                    ReleaseYear = x.ReleaseYear
                })
                .ToListAsync();
        }

        public async Task<AnimeCardVM?> GetRandomAsync(int? exceptId)
        {
            return await _context.Animes
                .Where(x => x.Id != exceptId && x.Seasons.Any(s => s.Episodes.Any()))
                .OrderBy(x => Guid.NewGuid())
                .Select(ToCard)
                .FirstOrDefaultAsync();
        }

        public async Task<PaginatedVM<AnimeListVM>> GetListAsync(string? search, int page)
        {
            var query = _context.Animes.AsQueryable();

            if (!string.IsNullOrWhiteSpace(search))
            {
                search = search.Trim();
                query = query.Where(x => x.Title.Contains(search));
            }

            var count = await query.CountAsync();
            var totalPages = Math.Max(1, (int)Math.Ceiling(count / (double)ListPageSize));
            page = Math.Clamp(page, 1, totalPages);

            return new PaginatedVM<AnimeListVM>
            {
                Items = await query
                    .OrderByDescending(x => x.CreatedAt)
                    .ThenByDescending(x => x.Id)
                    .Skip((page - 1) * ListPageSize)
                    .Take(ListPageSize)
                    .Select(ToList)
                    .ToListAsync(),
                Page = page,
                TotalPages = totalPages,
                TotalCount = count
            };
        }

        public async Task<AnimeFormVM?> GetForUpdateAsync(int id)
        {
            return await _context.Animes
                .Where(x => x.Id == id)
                .Select(x => new AnimeFormVM
                {
                    Id = x.Id,
                    Title = x.Title,
                    Description = x.Description,
                    ReleaseYear = x.ReleaseYear,
                    Rating = x.Rating,
                    Status = x.Status,
                    IsFeatured = x.IsFeatured,
                    StudioId = x.StudioId,
                    PosterUrl = x.PosterUrl,
                    BannerUrl = x.BannerUrl,
                    TrailerId = x.TrailerId,
                    Color = x.Color,
                    GenreIds = x.AnimeGenres.Select(g => g.GenreId).ToList()
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Result> CreateAsync(AnimeFormVM vm)
        {
            if (vm.Poster == null && !IsAniListImage(vm.PosterUrl))
                return Result.Fail("Poster şəkli seç");

            var error = await CheckFormAsync(vm);
            if (error != null)
                return Result.Fail(error);

            var anime = new Anime
            {
                PosterUrl = vm.Poster == null ? vm.PosterUrl! : await _fileService.SaveImageAsync(vm.Poster, "posters")
            };

            if (vm.Banner != null)
                anime.BannerUrl = await _fileService.SaveImageAsync(vm.Banner, "banners");
            else if (IsAniListImage(vm.BannerUrl))
                anime.BannerUrl = vm.BannerUrl;

            FillAnime(anime, vm);

            await _context.Animes.AddAsync(anime);
            await _context.SaveChangesAsync();

            vm.Id = anime.Id;
            return Result.Ok($"\"{anime.Title}\" əlavə olundu");
        }

        public async Task<Result> UpdateAsync(AnimeFormVM vm)
        {
            var anime = await _context.Animes.Include(x => x.AnimeGenres).FirstOrDefaultAsync(x => x.Id == vm.Id);
            if (anime == null)
                return Result.Fail("Anime tapılmadı");

            var error = await CheckFormAsync(vm);
            if (error != null)
                return Result.Fail(error);

            if (vm.Poster != null)
            {
                var oldPoster = anime.PosterUrl;
                anime.PosterUrl = await _fileService.SaveImageAsync(vm.Poster, "posters");
                _fileService.DeleteImage(oldPoster);
            }

            if (vm.Banner != null)
            {
                var oldBanner = anime.BannerUrl;
                anime.BannerUrl = await _fileService.SaveImageAsync(vm.Banner, "banners");
                _fileService.DeleteImage(oldBanner);
            }

            FillAnime(anime, vm);
            await _context.SaveChangesAsync();

            return Result.Ok($"\"{anime.Title}\" yeniləndi");
        }

        public async Task<Result> DeleteAsync(int id)
        {
            var anime = await _context.Animes
                .Include(x => x.Seasons)
                .ThenInclude(x => x.Episodes)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (anime == null)
                return Result.Fail("Anime tapılmadı");

            anime.IsDeleted = true;

            foreach (var season in anime.Seasons)
            {
                season.IsDeleted = true;

                foreach (var episode in season.Episodes)
                    episode.IsDeleted = true;
            }

            await _context.SaveChangesAsync();
            return Result.Ok($"\"{anime.Title}\" silindi");
        }

        public async Task<List<string>> GetWallAsync()
        {
            return await _context.Animes
                .OrderByDescending(x => x.ViewCount)
                .Take(24)
                .Select(x => x.PosterUrl)
                .ToListAsync();
        }

        private async Task<List<GenreRowVM>> GetGenreRowsAsync()
        {
            var rows = await _context.Genres
                .Where(x => x.AnimeGenres.Count >= 4)
                .OrderByDescending(x => x.AnimeGenres.Count)
                .ThenBy(x => x.Name)
                .Take(4)
                .Select(x => new GenreRowVM { Id = x.Id, Name = x.Name })
                .ToListAsync();

            foreach (var row in rows)
            {
                row.Animes = await _context.Animes
                    .Where(x => x.AnimeGenres.Any(g => g.GenreId == row.Id))
                    .OrderByDescending(x => x.Rating)
                    .ThenBy(x => x.Id)
                    .Take(12)
                    .Select(ToCard)
                    .ToListAsync();
            }

            return rows;
        }

        private static bool IsAniListImage(string? url)
        {
            return url != null && url.StartsWith(AniListUrl) && url.Length <= 300;
        }

        private async Task<string?> CheckFormAsync(AnimeFormVM vm)
        {
            if (!await _context.Studios.AnyAsync(x => x.Id == vm.StudioId))
                return "Belə studiya yoxdur";

            var genreIds = vm.GenreIds.Distinct().ToList();
            if (await _context.Genres.CountAsync(x => genreIds.Contains(x.Id)) != genreIds.Count)
                return "Belə janr yoxdur";

            if (vm.Poster != null)
            {
                var error = await _fileService.CheckImageAsync(vm.Poster);
                if (error != null)
                    return "Poster: " + error;
            }

            if (vm.Banner != null)
            {
                var error = await _fileService.CheckImageAsync(vm.Banner);
                if (error != null)
                    return "Banner: " + error;
            }

            return null;
        }

        private static void FillAnime(Anime anime, AnimeFormVM vm)
        {
            anime.Title = vm.Title.Trim();
            anime.Description = vm.Description.Trim();
            anime.ReleaseYear = vm.ReleaseYear;
            anime.Rating = Math.Round(vm.Rating, 1);
            anime.Status = vm.Status;
            anime.IsFeatured = vm.IsFeatured;
            anime.Color = vm.Color;
            anime.TrailerId = vm.TrailerId;
            anime.StudioId = vm.StudioId;

            var genreIds = vm.GenreIds.Distinct().ToList();

            foreach (var item in anime.AnimeGenres.Where(x => !genreIds.Contains(x.GenreId)).ToList())
                anime.AnimeGenres.Remove(item);

            foreach (var genreId in genreIds.Where(id => anime.AnimeGenres.All(x => x.GenreId != id)))
                anime.AnimeGenres.Add(new AnimeGenre { GenreId = genreId });
        }
    }
}
