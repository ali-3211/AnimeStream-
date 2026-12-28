using AnimeStream.Buisnes.DTOs.HomeDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IHomeService
    {
        Task<HomeDto> GetAsync(string? userId);
    }
}
