using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.ViewModels.CommentVMs;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<CommentVM>> GetAllAsync(int episodeId, string? userId, bool isAdmin);
        Task<CommentVM?> CreateAsync(CommentCreateVM vm, string userId);
        Task<Result> DeleteAsync(int id, string userId, bool isAdmin);
    }
}
