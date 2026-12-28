namespace AnimeStream.Buisnes.DTOs.SeasonDtos
{
    public class AnimeSeasonsDto
    {
        public int AnimeId { get; set; }
        public string AnimeTitle { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public List<SeasonDto> Seasons { get; set; } = new List<SeasonDto>();
        public SeasonFormDto NewSeason { get; set; } = new SeasonFormDto();
    }
}
