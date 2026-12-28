using AnimeStream.Buisnes.DTOs.CommonDtos;

namespace AnimeStream.Buisnes.DTOs.AnimeDtos
{
    public class AnimeCatalogDto
    {
        public AnimeFilterDto Filter { get; set; } = new AnimeFilterDto();
        public PaginatedDto<AnimeCardDto> Animes { get; set; } = new PaginatedDto<AnimeCardDto>();
        public List<NameListDto> Genres { get; set; } = new List<NameListDto>();
    }
}
