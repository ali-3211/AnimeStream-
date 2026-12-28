namespace AnimeStream.Buisnes.DTOs.EpisodeDtos
{
    public class CalendarDayDto
    {
        public DateTime Date { get; set; }
        public List<EpisodeDto> Episodes { get; set; } = new List<EpisodeDto>();
    }
}
