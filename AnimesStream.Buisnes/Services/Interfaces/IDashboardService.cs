using AnimeStream.Buisnes.DTOs.DashboardDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardDto> GetAsync();
    }
}
