using AnimeStream.Buisnes.DTOs.AnimeDtos;
using AnimeStream.Buisnes.DTOs.MembershipDtos;
using AnimeStream.Buisnes.DTOs.UserDtos;

namespace AnimeStream.Buisnes.DTOs.DashboardDtos
{
    public class DashboardDto
    {
        public int UserCount { get; set; }
        public int PremiumCount { get; set; }
        public int AnimeCount { get; set; }
        public int EpisodeCount { get; set; }
        public int CommentCount { get; set; }
        public decimal MonthlyIncome { get; set; }
        public List<UserListDto> LastUsers { get; set; } = new List<UserListDto>();
        public List<PaymentDto> LastPayments { get; set; } = new List<PaymentDto>();
        public List<AnimeListDto> TopAnimes { get; set; } = new List<AnimeListDto>();
    }
}
