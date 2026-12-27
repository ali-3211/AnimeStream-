using Microsoft.AspNetCore.Http;

namespace AnimeStream.Buisnes.Services.Interfaces
{
    public interface IFileService
    {
        Task<string?> CheckImageAsync(IFormFile file);
        Task<string?> CheckVideoAsync(IFormFile file);
        Task<string> SaveImageAsync(IFormFile file, string folder);
        Task<string> SaveVideoAsync(IFormFile file);
        string GetVideoPath(string videoUrl);
        void DeleteImage(string? url);
        void DeleteVideo(string? videoUrl);
    }
}
