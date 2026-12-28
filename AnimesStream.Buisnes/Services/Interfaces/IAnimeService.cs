using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.CommonDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IAnimeService
    {
        Task<AnimeCatalogDto> GetCatalogAsync(AnimeFilterDto filter);
        Task<AnimeDetailsDto?> GetDetailsAsync(int id, string? userId);
        Task<List<AnimeSearchDto>> SearchAsync(string? search);
        Task<AnimeCardDto?> GetRandomAsync(int? exceptId);
        Task<List<string>> GetWallAsync();
        Task<PaginatedDto<AnimeListDto>> GetListAsync(string? search, int page);
        Task<AnimeFormDto?> GetForUpdateAsync(int id);
        Task<Result> CreateAsync(AnimeFormDto dto);
        Task<Result> UpdateAsync(AnimeFormDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
