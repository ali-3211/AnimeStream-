using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using AnimeStream.Buisnes.DTOs.SeasonDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IEpisodeService
    {
        Task<List<SeasonDto>> GetListAsync(int animeId, string? userId);
        Task<List<CalendarDayDto>> GetCalendarAsync();
        Task<AnimeSeasonsDto?> GetSeasonsAsync(int animeId);
        Task<Result> CreateSeasonAsync(SeasonFormDto dto);
        Task<Result> DeleteSeasonAsync(int id);
        Task<EpisodeFormDto?> GetForCreateAsync(int seasonId);
        Task<EpisodeFormDto?> GetForUpdateAsync(int id);
        Task<Result> CreateAsync(EpisodeFormDto dto);
        Task<Result> UpdateAsync(EpisodeFormDto dto);
        Task<Result> DeleteAsync(int id);
    }
}
