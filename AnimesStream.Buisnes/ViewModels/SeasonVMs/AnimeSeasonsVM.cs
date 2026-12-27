namespace AnimeStream.Buisnes.ViewModels.SeasonVMs
{
    public class AnimeSeasonsVM
    {
        public int AnimeId { get; set; }
        public string AnimeTitle { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public List<SeasonVM> Seasons { get; set; } = new List<SeasonVM>();
        public SeasonFormVM NewSeason { get; set; } = new SeasonFormVM();
    }
}
