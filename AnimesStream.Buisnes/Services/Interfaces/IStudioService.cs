using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.CommonVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IStudioService
    {
        Task<List<NameListVM>> GetAllAsync();
        Task<Result> CreateAsync(NameFormVM vm);
        Task<Result> UpdateAsync(NameFormVM vm);
        Task<Result> DeleteAsync(int id);
    }
}
