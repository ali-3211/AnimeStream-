using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Core.Entities;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class FavoriteService : IFavoriteService
    {
        private readonly AppDbContext _context;

        public FavoriteService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<AnimeCardVM>> GetAllAsync(string userId)
        {
            return await _context.Favorites
                .Where(x => x.AppUserId == userId)
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new AnimeCardVM
                {
                    Id = x.AnimeId,
                    Title = x.Anime.Title,
                    Description = x.Anime.Description,
                    PosterUrl = x.Anime.PosterUrl,
                    BannerUrl = x.Anime.BannerUrl,
                    Color = x.Anime.Color,
                    ReleaseYear = x.Anime.ReleaseYear,
                    Rating = x.Anime.Rating,
                    ViewCount = x.Anime.ViewCount,
                    Status = x.Anime.Status,
                    EpisodeCount = x.Anime.Seasons.SelectMany(s => s.Episodes).Count(),
                    Genres = x.Anime.AnimeGenres.Select(g => g.Genre.Name).ToList()
                })
                .ToListAsync();
        }

        public async Task<bool?> ToggleAsync(int animeId, string userId)
        {
            if (!await _context.Animes.AnyAsync(x => x.Id == animeId))
                return null;

            var deleted = await _context.Favorites
                .Where(x => x.AnimeId == animeId && x.AppUserId == userId)
                .ExecuteDeleteAsync();

            if (deleted > 0)
                return false;

            try
            {
                await _context.Favorites.AddAsync(new Favorite { AnimeId = animeId, AppUserId = userId });
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException)
            {
                return true;
            }

            return true;
        }
    }
}
