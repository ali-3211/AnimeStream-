using AnimeStream.Buisnes.Services.Interfaces;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Core.Enums;
using Microsoft.Extensions.Logging;
using System.Net.Http.Json;
using System.Text.Json;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class AniListService : IAniListService
    {
        private const string Query = "query($search:String){Page(perPage:6){media(search:$search,type:ANIME,isAdult:false){title{romaji english} startDate{year} averageScore status genres studios(isMain:true){nodes{name}} coverImage{extraLarge color} bannerImage trailer{id site}}}}";

        private static readonly Dictionary<string, string> GenreNames = new Dictionary<string, string>
        {
            ["Action"] = "Döyüş",
            ["Adventure"] = "Macəra",
            ["Drama"] = "Dram",
            ["Fantasy"] = "Fantastika",
            ["Supernatural"] = "Fövqəltəbii",
            ["Comedy"] = "Komediya",
            ["Horror"] = "Dəhşət",
            ["Mystery"] = "Sirr",
            ["Psychological"] = "Psixoloji",
            ["Sci-Fi"] = "Elmi fantastika",
            ["Thriller"] = "Triller",
            ["Sports"] = "İdman",
            ["Slice of Life"] = "Gündəlik həyat",
            ["Romance"] = "Romantika"
        };

        private readonly HttpClient _httpClient;
        private readonly ILogger<AniListService> _logger;

        public AniListService(HttpClient httpClient, ILogger<AniListService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        public async Task<List<AniListVM>?> SearchAsync(string search)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("https://graphql.anilist.co", new { query = Query, variables = new { search } });
                if (!response.IsSuccessStatusCode)
                    return null;

                using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());

                return document.RootElement
                    .GetProperty("data").GetProperty("Page").GetProperty("media")
                    .EnumerateArray()
                    .Select(ToVM)
                    .ToList();
            }
            catch (Exception ex) when (ex is HttpRequestException || ex is TaskCanceledException || ex is JsonException)
            {
                _logger.LogWarning(ex, "AniList cavab vermedi");
                return null;
            }
        }

        private static AniListVM ToVM(JsonElement item)
        {
            var title = item.GetProperty("title");
            var cover = item.GetProperty("coverImage");
            var trailer = item.GetProperty("trailer");
            var studio = item.GetProperty("studios").GetProperty("nodes").EnumerateArray().FirstOrDefault();
            var isYouTube = trailer.ValueKind == JsonValueKind.Object && GetText(trailer, "site") == "youtube";

            return new AniListVM
            {
                Title = GetText(title, "english") ?? GetText(title, "romaji") ?? "",
                ReleaseYear = GetNumber(item.GetProperty("startDate"), "year"),
                Rating = GetNumber(item, "averageScore") / 10.0,
                Status = GetStatus(GetText(item, "status")),
                Color = GetText(cover, "color") ?? "#e11d2a",
                PosterUrl = GetText(cover, "extraLarge") ?? "",
                BannerUrl = GetText(item, "bannerImage"),
                TrailerId = isYouTube ? GetText(trailer, "id")?.Trim() : null,
                Studio = studio.ValueKind == JsonValueKind.Object ? GetText(studio, "name") : null,
                Genres = item.GetProperty("genres")
                    .EnumerateArray()
                    .Select(x => x.GetString()!)
                    .Where(GenreNames.ContainsKey)
                    .Select(x => GenreNames[x])
                    .ToList()
            };
        }

        private static AnimeStatus GetStatus(string? status)
        {
            switch (status)
            {
                case "FINISHED":
                    return AnimeStatus.Completed;
                case "NOT_YET_RELEASED":
                    return AnimeStatus.Upcoming;
                default:
                    return AnimeStatus.Ongoing;
            }
        }

        private static string? GetText(JsonElement item, string name)
        {
            return item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;
        }

        private static int GetNumber(JsonElement item, string name)
        {
            return item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number ? value.GetInt32() : 0;
        }
    }
}
