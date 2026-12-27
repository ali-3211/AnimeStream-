using AnimeStream.Core.Entities;
using AnimeStream.Core.Enums;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;

namespace AnimeStream.Dal.Seed
{
    public static class DataSeeder
    {
        private const string ImageUrl = "https://s4.anilist.co/file/anilistcdn/media/anime/";

        public static async Task SeedAsync(AppDbContext context)
        {
            if (!await context.MembershipPlans.AnyAsync())
            {
                await context.MembershipPlans.AddRangeAsync(
                    new MembershipPlan { Name = "1 aylıq", Description = "Bütün premium bölümlər 30 gün açıqdır", Price = 4.99m, DurationDays = 30 },
                    new MembershipPlan { Name = "3 aylıq", Description = "Bir mövsümü sona qədər izləmək üçün", Price = 12.99m, DurationDays = 90 },
                    new MembershipPlan { Name = "İllik", Description = "Bütün il, ən ucuz aylıq qiymətlə", Price = 39.99m, DurationDays = 365 });
                await context.SaveChangesAsync();
            }

            if (await context.Animes.IgnoreQueryFilters().AnyAsync(x => x.PosterUrl.StartsWith(ImageUrl)))
                return;

            var genres = await context.Genres.ToDictionaryAsync(x => x.Name);
            var studios = await context.Studios.ToDictionaryAsync(x => x.Name);
            var list = AnimeData.GetAll();

            for (int i = list.Count - 1; i >= 0; i--)
            {
                await context.Animes.AddAsync(CreateAnime(list[i], i, genres, studios));
                await context.SaveChangesAsync();
            }
        }

        private static Anime CreateAnime(SeedAnime item, int index, Dictionary<string, Genre> genres, Dictionary<string, Studio> studios)
        {
            if (!studios.ContainsKey(item.Studio))
                studios[item.Studio] = new Studio { Name = item.Studio };

            foreach (var name in item.Genres.Where(x => !genres.ContainsKey(x)))
                genres[name] = new Genre { Name = name };

            var season = new Season { SeasonNumber = 1 };

            for (int i = 0; i < item.Episodes.Length; i++)
            {
                season.Episodes.Add(new Episode
                {
                    EpisodeNumber = i + 1,
                    Title = item.Episodes[i][0],
                    ThumbnailUrl = item.Episodes[i][1],
                    YouTubeId = item.Episodes[i][2],
                    VideoUrl = $"demo-{(index + i) % 4 + 1}.mp4",
                    IsPremium = i >= 3 && index % 2 == 1,
                    ViewCount = item.Views / (item.Episodes.Length + i),
                    CreatedAt = DateTime.UtcNow.AddHours(-(index * 5 + (item.Episodes.Length - 1 - i) * 26 + 1))
                });
            }

            return new Anime
            {
                Title = item.Title,
                Description = item.Description,
                PosterUrl = ImageUrl + item.Poster,
                BannerUrl = ImageUrl + item.Banner,
                TrailerId = item.TrailerId,
                Color = item.Color,
                ReleaseYear = item.Year,
                Rating = item.Rating,
                ViewCount = item.Views,
                Status = item.IsOngoing ? AnimeStatus.Ongoing : AnimeStatus.Completed,
                IsFeatured = item.IsFeatured,
                CreatedAt = DateTime.UtcNow.AddHours(-index),
                Studio = studios[item.Studio],
                AnimeGenres = item.Genres.Select(x => new AnimeGenre { Genre = genres[x] }).ToList(),
                Seasons = new List<Season> { season }
            };
        }
    }
}
