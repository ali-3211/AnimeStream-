using AnimeStream.Buisnes.ViewModels.AnimeVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IFavoriteService
    {
        Task<List<AnimeCardVM>> GetAllAsync(string userId);
        Task<bool?> ToggleAsync(int animeId, string userId);
    }
}
