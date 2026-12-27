using AnimeStream.Core.Entities.Common;
using AnimeStream.Core.Enums;

namespace AnimeStream.Core.Entities
{
    public class Anime : BaseEntity
    {
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public string? BannerUrl { get; set; }
        public string? TrailerId { get; set; }
        public string Color { get; set; } = "#ff2b4e";
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public int ViewCount { get; set; }
        public bool IsFeatured { get; set; }
        public AnimeStatus Status { get; set; }

        public int StudioId { get; set; }
        public Studio Studio { get; set; } = null!;

        public ICollection<AnimeGenre> AnimeGenres { get; set; } = new List<AnimeGenre>();
        public ICollection<Season> Seasons { get; set; } = new List<Season>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
    }
}
