using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AnimeCardVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public string? BannerUrl { get; set; }
        public string? TrailerId { get; set; }
        public string Color { get; set; } = null!;
        public int ReleaseYear { get; set; }
        public double Rating { get; set; }
        public int ViewCount { get; set; }
        public AnimeStatus Status { get; set; }
        public int EpisodeCount { get; set; }
        public int? FirstEpisodeId { get; set; }
        public List<string> Genres { get; set; } = new List<string>();

        public string Rank
        {
            get
            {
                if (Rating >= 9)
                    return "S";
                if (Rating >= 8.5)
                    return "A";
                if (Rating >= 8)
                    return "B";
                if (Rating > 0)
                    return "C";

                return "?";
            }
        }
    }
}
