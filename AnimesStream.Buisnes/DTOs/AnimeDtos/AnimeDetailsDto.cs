using AnimeStream.Buisnes.DTOs.SeasonDtos;

namespace AnimeStream.Buisnes.DTOs.AnimeDtos
{
    public class AnimeDetailsDto
    {
        public AnimeCardDto Anime { get; set; } = null!;
        public string StudioName { get; set; } = null!;
        public int FavoriteCount { get; set; }
        public bool IsFavorite { get; set; }
        public int? ContinueEpisodeId { get; set; }
        public List<SeasonDto> Seasons { get; set; } = new List<SeasonDto>();
        public List<AnimeCardDto> Similar { get; set; } = new List<AnimeCardDto>();
    }
}
