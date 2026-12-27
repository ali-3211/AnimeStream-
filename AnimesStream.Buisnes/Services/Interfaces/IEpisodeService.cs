using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;
using AnimeStream.Buisnes.ViewModels.SeasonVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IEpisodeService
    {
        Task<List<SeasonVM>> GetListAsync(int animeId, string? userId);
        Task<List<CalendarDayVM>> GetCalendarAsync();
        Task<AnimeSeasonsVM?> GetSeasonsAsync(int animeId);
        Task<Result> CreateSeasonAsync(SeasonFormVM vm);
        Task<Result> DeleteSeasonAsync(int id);
        Task<EpisodeFormVM?> GetForCreateAsync(int seasonId);
        Task<EpisodeFormVM?> GetForUpdateAsync(int id);
        Task<Result> CreateAsync(EpisodeFormVM vm);
        Task<Result> UpdateAsync(EpisodeFormVM vm);
        Task<Result> DeleteAsync(int id);
    }
}
