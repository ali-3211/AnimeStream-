using AnimeStream.Buisnes.Services.Interfaces;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;

namespace AnimeStream.Buisnes.Services.Implements
{
    public class FileService : IFileService
    {
        private const long MaxImageSize = 5 * 1024 * 1024;
        private const long MaxVideoSize = 1024L * 1024 * 1024;

        private readonly IWebHostEnvironment _env;

        public FileService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public async Task<string?> CheckImageAsync(IFormFile file)
        {
            var extension = GetExtension(file);

            if (extension != ".jpg" && extension != ".jpeg" && extension != ".png" && extension != ".webp")
                return "Şəkil jpg, png və ya webp olmalıdır";

            if (file.Length > MaxImageSize)
                return "Şəkil ən çox 5 MB ola bilər";

            var bytes = await ReadStartAsync(file);
            var isJpg = bytes[0] == 0xFF && bytes[1] == 0xD8;
            var isPng = bytes[0] == 0x89 && bytes[1] == 'P' && bytes[2] == 'N' && bytes[3] == 'G';
            var isWebp = bytes[8] == 'W' && bytes[9] == 'E' && bytes[10] == 'B' && bytes[11] == 'P';

            if (!isJpg && !isPng && !isWebp)
                return "Bu fayl şəkil deyil";

            return null;
        }

        public async Task<string?> CheckVideoAsync(IFormFile file)
        {
            var extension = GetExtension(file);

            if (extension != ".mp4" && extension != ".webm")
                return "Video mp4 və ya webm olmalıdır";

            if (file.Length > MaxVideoSize)
                return "Video ən çox 1 GB ola bilər";

            var bytes = await ReadStartAsync(file);
            var isMp4 = bytes[4] == 'f' && bytes[5] == 't' && bytes[6] == 'y' && bytes[7] == 'p';
            var isWebm = bytes[0] == 0x1A && bytes[1] == 0x45 && bytes[2] == 0xDF && bytes[3] == 0xA3;

            if (!isMp4 && !isWebm)
                return "Bu fayl video deyil";

            return null;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            var directory = Path.Combine(_env.WebRootPath, "uploads", folder);
            var fileName = await SaveAsync(file, directory);
            return $"/uploads/{folder}/{fileName}";
        }

        public async Task<string> SaveVideoAsync(IFormFile file)
        {
            return await SaveAsync(file, GetVideoFolder());
        }

        public string GetVideoPath(string videoUrl)
        {
            return Path.Combine(GetVideoFolder(), Path.GetFileName(videoUrl));
        }

        public void DeleteImage(string? url)
        {
            if (string.IsNullOrEmpty(url) || !url.StartsWith("/uploads/"))
                return;

            DeleteFile(Path.Combine(_env.WebRootPath, url.TrimStart('/').Replace('/', Path.DirectorySeparatorChar)));
        }

        public void DeleteVideo(string? videoUrl)
        {
            if (string.IsNullOrEmpty(videoUrl) || videoUrl.StartsWith("demo-"))
                return;

            DeleteFile(GetVideoPath(videoUrl));
        }

        private string GetVideoFolder()
        {
            return Path.Combine(_env.ContentRootPath, "Storage", "videos");
        }

        private static string GetExtension(IFormFile file)
        {
            return Path.GetExtension(file.FileName).ToLowerInvariant();
        }

        private static async Task<byte[]> ReadStartAsync(IFormFile file)
        {
            var bytes = new byte[12];
            using var stream = file.OpenReadStream();
            await stream.ReadAtLeastAsync(bytes, bytes.Length, false);
            return bytes;
        }

        private static async Task<string> SaveAsync(IFormFile file, string directory)
        {
            Directory.CreateDirectory(directory);

            var fileName = Guid.NewGuid().ToString("N") + GetExtension(file);
            using var stream = new FileStream(Path.Combine(directory, fileName), FileMode.Create);
            await file.CopyToAsync(stream);

            return fileName;
        }

        private static void DeleteFile(string path)
        {
            try
            {
                if (File.Exists(path))
                    File.Delete(path);
            }
            catch (IOException)
            {
            }
        }
    }
}
