using AnimeStream.Buisnes.ViewModels.AnimeVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IAniListService
    {
        Task<List<AniListVM>?> SearchAsync(string search);
    }
}
