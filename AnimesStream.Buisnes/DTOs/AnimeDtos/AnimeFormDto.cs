using AnimeStream.Core.Enums;
using Microsoft.AspNetCore.Http;

namespace AnimeStream.Buisnes.DTOs.AnimeDtos
{
    public class AnimeFormDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = null!;
        public string Description { get; set; } = null!;
        public int ReleaseYear { get; set; } = DateTime.UtcNow.Year;
        public double Rating { get; set; }
        public AnimeStatus Status { get; set; } = AnimeStatus.Ongoing;
        public string Color { get; set; } = "#ff2b4e";
        public string? TrailerId { get; set; }
        public bool IsFeatured { get; set; }
        public int StudioId { get; set; }
        public List<int> GenreIds { get; set; } = new List<int>();
        public IFormFile? Poster { get; set; }
        public IFormFile? Banner { get; set; }
        public string? PosterUrl { get; set; }
        public string? BannerUrl { get; set; }
    }
}
