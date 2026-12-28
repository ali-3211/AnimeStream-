using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.EpisodeDtos;

namespace AnimeStream.Buisnes.DTOs.HomeDtos
{
    public class HomeDto
    {
        public List<AnimeCardDto> Featured { get; set; } = new List<AnimeCardDto>();
        public List<EpisodeDto> Continue { get; set; } = new List<EpisodeDto>();
        public List<AnimeCardDto> Popular { get; set; } = new List<AnimeCardDto>();
        public List<EpisodeDto> NewEpisodes { get; set; } = new List<EpisodeDto>();
        public List<AnimeCardDto> NewAnimes { get; set; } = new List<AnimeCardDto>();
        public List<GenreRowDto> GenreRows { get; set; } = new List<GenreRowDto>();
        public bool IsPremium { get; set; }
    }
}
