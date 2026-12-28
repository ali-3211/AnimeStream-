using AnimeStream.Buisnes.DTOs.CommentDtos;
using AnimeStream.Buisnes.DTOs.EpisodeDtos;
using AnimeStream.Buisnes.DTOs.SeasonDtos;

namespace AnimeStream.Buisnes.DTOs.WatchDtos
{
    public class WatchDto
    {
        public EpisodeDto Episode { get; set; } = null!;
        public string PosterUrl { get; set; } = null!;
        public string? BannerUrl { get; set; }
        public string? SeasonTitle { get; set; }
        public bool CanWatch { get; set; }
        public string? TrailerId { get; set; }
        public bool IsDemo { get; set; }
        public int LikeCount { get; set; }
        public bool IsLiked { get; set; }
        public int CommentCount { get; set; }
        public int? PreviousEpisodeId { get; set; }
        public EpisodeDto? NextEpisode { get; set; }
        public List<SeasonDto> Seasons { get; set; } = new List<SeasonDto>();
        public List<CommentDto> Comments { get; set; } = new List<CommentDto>();
    }
}
