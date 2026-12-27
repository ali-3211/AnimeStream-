using AnimeStream.Core.Entities.Common;

namespace AnimeStream.Core.Entities
{
    public class Episode : BaseEntity
    {
        public int EpisodeNumber { get; set; }
        public string Title { get; set; } = null!;
        public string VideoUrl { get; set; } = null!;
        public string? YouTubeId { get; set; }
        public string? ThumbnailUrl { get; set; }
        public int DurationSeconds { get; set; }
        public int ViewCount { get; set; }
        public bool IsPremium { get; set; }

        public int SeasonId { get; set; }
        public Season Season { get; set; } = null!;

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<EpisodeLike> Likes { get; set; } = new List<EpisodeLike>();
    }
}
