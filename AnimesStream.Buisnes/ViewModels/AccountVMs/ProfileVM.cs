using AnimeStream.Buisnes.ViewModels.MembershipVMs;

namespace AnimeStream.Buisnes.ViewModels.AccountVMs
{
    public class ProfileVM
    {
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PremiumUntil { get; set; }
        public int CommentCount { get; set; }
        public int LikeCount { get; set; }
        public int WatchedCount { get; set; }

        public bool IsPremium => PremiumUntil > DateTime.UtcNow;

        public ProfileUpdateVM Update { get; set; } = new ProfileUpdateVM();
        public ChangePasswordVM Password { get; set; } = new ChangePasswordVM();
        public List<PaymentVM> Payments { get; set; } = new List<PaymentVM>();
    }
}
