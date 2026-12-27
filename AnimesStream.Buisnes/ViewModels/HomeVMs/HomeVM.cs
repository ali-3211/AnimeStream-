using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;

namespace AnimeStream.Buisnes.ViewModels.HomeVMs
{
    public class HomeVM
    {
        public List<AnimeCardVM> Featured { get; set; } = new List<AnimeCardVM>();
        public List<EpisodeVM> Continue { get; set; } = new List<EpisodeVM>();
        public List<AnimeCardVM> Popular { get; set; } = new List<AnimeCardVM>();
        public List<EpisodeVM> NewEpisodes { get; set; } = new List<EpisodeVM>();
        public List<AnimeCardVM> NewAnimes { get; set; } = new List<AnimeCardVM>();
        public List<GenreRowVM> GenreRows { get; set; } = new List<GenreRowVM>();
        public bool IsPremium { get; set; }
    }
}
