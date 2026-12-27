using AnimeStream.Core.Enums;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace AnimeStream.Buisnes.ViewModels.AnimeVMs
{
    public class AnimeFormVM
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Adı yaz")]
        [StringLength(150, ErrorMessage = "Ad ən çox 150 simvol ola bilər")]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Təsviri yaz")]
        [StringLength(2000, MinimumLength = 10, ErrorMessage = "Təsvir 10-2000 simvol olmalıdır")]
        public string Description { get; set; } = null!;

        [Range(1950, 2100, ErrorMessage = "İl 1950-2100 arası olmalıdır")]
        public int ReleaseYear { get; set; } = DateTime.UtcNow.Year;

        [Range(0, 10, ErrorMessage = "Reytinq 0-10 arası olmalıdır")]
        public double Rating { get; set; }

        [EnumDataType(typeof(AnimeStatus), ErrorMessage = "Status seç")]
        public AnimeStatus Status { get; set; } = AnimeStatus.Ongoing;

        [Required(ErrorMessage = "Rəng seç")]
        [RegularExpression("^#[0-9a-fA-F]{6}$", ErrorMessage = "Rəng #ff2b4e formatında olmalıdır")]
        public string Color { get; set; } = "#ff2b4e";

        [RegularExpression("^[a-zA-Z0-9_-]{11}$", ErrorMessage = "YouTube kodu 11 simvoldur, məsələn RIyb52EMx8c")]
        public string? TrailerId { get; set; }

        public bool IsFeatured { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Studiya seç")]
        public int StudioId { get; set; }

        [Required(ErrorMessage = "Ən azı bir janr seç")]
        [MinLength(1, ErrorMessage = "Ən azı bir janr seç")]
        public List<int> GenreIds { get; set; } = new List<int>();

        public IFormFile? Poster { get; set; }
        public IFormFile? Banner { get; set; }

        public string? PosterUrl { get; set; }
        public string? BannerUrl { get; set; }
    }
}
