using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.EpisodeVMs
{
    public class EpisodeFormVM
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Sezon seç")]
        public int SeasonId { get; set; }

        [Range(1, 5000, ErrorMessage = "Bölüm nömrəsi 1-dən böyük olmalıdır")]
        public int EpisodeNumber { get; set; } = 1;

        [Required(ErrorMessage = "Bölümün adını yaz")]
        [StringLength(150, ErrorMessage = "Ad ən çox 150 simvol ola bilər")]
        public string Title { get; set; } = null!;

        [RegularExpression("^[a-zA-Z0-9_-]{11}$", ErrorMessage = "YouTube kodu 11 simvoldur, məsələn RIyb52EMx8c")]
        public string? YouTubeId { get; set; }

        public bool IsPremium { get; set; }

        [Range(0, 86400, ErrorMessage = "Müddət düzgün deyil")]
        public int DurationSeconds { get; set; }

        public IFormFile? Video { get; set; }
        public IFormFile? Thumbnail { get; set; }

        public string? ThumbnailUrl { get; set; }
        public int AnimeId { get; set; }
        public string? AnimeTitle { get; set; }
        public int SeasonNumber { get; set; }
    }
}
