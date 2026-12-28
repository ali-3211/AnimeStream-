using AnimeStream.Buisnes.DTOs.EpisodeDtos;

namespace AnimeStream.Buisnes.DTOs.SeasonDtos
{
    public class SeasonDto
    {
        public int Id { get; set; }
        public int SeasonNumber { get; set; }
        public string? Title { get; set; }
        public List<EpisodeDto> Episodes { get; set; } = new List<EpisodeDto>();
    }
}
