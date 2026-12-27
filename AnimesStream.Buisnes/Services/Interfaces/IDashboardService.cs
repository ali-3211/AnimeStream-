using AnimeStream.Buisnes.ViewModels.DashboardVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardVM> GetAsync();
    }
}
