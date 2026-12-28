using AnimeStream.Buisnes.DTOs.AnimeDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IAniListService
    {
        Task<List<AniListDto>?> SearchAsync(string search);
    }
}
