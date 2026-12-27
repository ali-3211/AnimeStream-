namespace AnimeStream.Core.Entities
{
    public class EpisodeLike
    {
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public int EpisodeId { get; set; }
        public Episode Episode { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
