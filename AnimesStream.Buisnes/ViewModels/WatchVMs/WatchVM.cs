using AnimeStream.Buisnes.ViewModels.CommentVMs;
using AnimeStream.Buisnes.ViewModels.EpisodeVMs;
using AnimeStream.Buisnes.ViewModels.SeasonVMs;

namespace AnimeStream.Buisnes.ViewModels.WatchVMs
{
    public class WatchVM
    {
        public EpisodeVM Episode { get; set; } = null!;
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
        public EpisodeVM? NextEpisode { get; set; }
        public List<SeasonVM> Seasons { get; set; } = new List<SeasonVM>();
        public List<CommentVM> Comments { get; set; } = new List<CommentVM>();
    }
}
