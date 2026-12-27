using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AnimeFilterVM
    {
        public string? Search { get; set; }
        public int? GenreId { get; set; }
        public AnimeStatus? Status { get; set; }
        public string? Sort { get; set; }
        public int Page { get; set; } = 1;
    }
}
