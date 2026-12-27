using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AniListVM
    {
        public string Title { get; set; } = null!;
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public AnimeStatus Status { get; set; }
        public string Color { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public string? BannerUrl { get; set; }
        public string? TrailerId { get; set; }
        public string? Studio { get; set; }
        public List<string> Genres { get; set; } = new List<string>();
    }
}
