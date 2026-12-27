using AnimeStream.Buisnes.ViewModels.SeasonVMs;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AnimeDetailsVM
    {
        public AnimeCardVM Anime { get; set; } = null!;
        public string StudioName { get; set; } = null!;
        public int FavoriteCount { get; set; }
        public bool IsFavorite { get; set; }
        public int? ContinueEpisodeId { get; set; }
        public List<SeasonVM> Seasons { get; set; } = new List<SeasonVM>();
        public List<AnimeCardVM> Similar { get; set; } = new List<AnimeCardVM>();
    }
}
