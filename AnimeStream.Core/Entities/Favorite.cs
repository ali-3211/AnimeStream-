namespace AnimeStream.Core.Entities
{
    public class Favorite
    {
        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public int AnimeId { get; set; }
        public Anime Anime { get; set; } = null!;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
