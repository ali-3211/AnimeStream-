using AnimeStream.Buisnes.DTOs.AnimeDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<AnimeCardDto>> GetAllAsync(string userId);
        Task<bool?> ToggleAsync(int animeId, string userId);
    }
}
