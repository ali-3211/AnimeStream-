using Microsoft.AspNetCore.Identity;

namespace AnimeStream.Core.Entities
{
    public class AppUser : IdentityUser
    {
        public string FullName { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public bool IsBanned { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? PremiumUntil { get; set; }

        public ICollection<Comment> Comments { get; set; } = new List<Comment>();
        public ICollection<EpisodeLike> EpisodeLikes { get; set; } = new List<EpisodeLike>();
        public ICollection<Favorite> Favorites { get; set; } = new List<Favorite>();
        public ICollection<WatchHistory> WatchHistories { get; set; } = new List<WatchHistory>();
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
