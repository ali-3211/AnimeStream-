namespace AnimeStream.Core.Entities
{
    public class WatchHistory
    {
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public int EpisodeId { get; set; }
        public Episode Episode { get; set; } = null!;

        public int Position { get; set; }
        public bool IsFinished { get; set; }
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
