using AnimeStream.Buisnes.ViewModels.EpisodeVMs;

namespace AnimeStream.Buisnes.ViewModels.SeasonVMs
{
    public class SeasonVM
    {
        public int Id { get; set; }
        public int SeasonNumber { get; set; }
        public string? Title { get; set; }
        public List<EpisodeVM> Episodes { get; set; } = new List<EpisodeVM>();
    }
}
