using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.DTOs.CommonDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IStudioService
    {
        Task<List<NameListDto>> GetAllAsync();
        Task<Result> CreateAsync(NameFormDto dto);
        Task<Result> UpdateAsync(NameFormDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
