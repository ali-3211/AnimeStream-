namespace AnimeStream.Buisnes.ViewModels.EpisodeVMs
{
    public class CalendarDayVM
    {
        public DateTime Date { get; set; }
        public List<EpisodeVM> Episodes { get; set; } = new List<EpisodeVM>();
    }
}
