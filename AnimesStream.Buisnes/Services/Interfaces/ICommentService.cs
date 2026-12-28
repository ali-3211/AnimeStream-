using AnimeStream.Buisnes.Helpers;
using AnimeStream.Buisnes.DTOs.CommentDtos;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface ICommentService
    {
        Task<List<CommentDto>> GetAllAsync(int episodeId, string? userId, bool isAdmin);
        Task<CommentDto?> CreateAsync(CommentCreateDto dto, string userId);
        Task<Result> DeleteAsync(int id, string userId, bool isAdmin);
    }
}
