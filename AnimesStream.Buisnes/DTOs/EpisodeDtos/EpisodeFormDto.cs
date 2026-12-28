using Microsoft.AspNetCore.Http;

namespace AnimeStream.Buisnes.DTOs.EpisodeDtos
{
    public class EpisodeFormDto
    {
        public int Id { get; set; }
        public int SeasonId { get; set; }
        public int EpisodeNumber { get; set; } = 1;
        public string Title { get; set; } = null!;
        public string? YouTubeId { get; set; }
        public bool IsPremium { get; set; }
        public int DurationSeconds { get; set; }
        public IFormFile? Video { get; set; }
        public IFormFile? Thumbnail { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int AnimeId { get; set; }
        public string? AnimeTitle { get; set; }
        public int SeasonNumber { get; set; }
    }
}
