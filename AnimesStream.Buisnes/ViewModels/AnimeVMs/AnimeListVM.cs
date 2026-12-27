using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AnimeListVM
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public string StudioName { get; set; } = null!;
        public AnimeStatus Status { get; set; }
        public int ReleaseYear { get; set; }
        public int EpisodeCount { get; set; }
        public int ViewCount { get; set; }
        public bool IsFeatured { get; set; }
    }
}
