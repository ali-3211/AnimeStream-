using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Buisnes.ViewModels.CommonVMs;
using AnimeStream.Buisnes.ViewModels.HomeVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IAnimeService
    {
        Task<HomeVM> GetHomeAsync(string? userId);
        Task<AnimeCatalogVM> GetCatalogAsync(AnimeFilterVM filter);
        Task<AnimeDetailsVM?> GetDetailsAsync(int id, string? userId);
        Task<List<AnimeSearchVM>> SearchAsync(string? search);
        Task<AnimeCardVM?> GetRandomAsync(int? exceptId);
        Task<List<string>> GetWallAsync();
        Task<PaginatedVM<AnimeListVM>> GetListAsync(string? search, int page);
        Task<AnimeFormVM?> GetForUpdateAsync(int id);
        Task<Result> CreateAsync(AnimeFormVM vm);
        Task<Result> UpdateAsync(AnimeFormVM vm);
        Task<Result> DeleteAsync(int id);
    }
}
