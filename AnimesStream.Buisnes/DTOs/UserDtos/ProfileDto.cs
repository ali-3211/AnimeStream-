using AnimeStream.Buisnes.DTOs.MembershipDtos;

namespace AnimeStream.Buisnes.DTOs.UserDtos
{
    public class ProfileDto
    {
        public string FullName { get; set; } = null!;
        public string UserName { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string? AvatarUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? PremiumUntil { get; set; }
        public int CommentCount { get; set; }
        public int LikeCount { get; set; }
        public int WatchedCount { get; set; }

        public bool IsPremium => PremiumUntil > DateTime.UtcNow;

        public ProfileUpdateDto Update { get; set; } = new ProfileUpdateDto();
        public ChangePasswordDto Password { get; set; } = new ChangePasswordDto();
        public List<PaymentDto> Payments { get; set; } = new List<PaymentDto>();
    }
}
