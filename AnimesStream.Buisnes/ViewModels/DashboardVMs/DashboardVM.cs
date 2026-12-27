using AnimeStream.Buisnes.ViewModels.AnimeVMs;
using AnimeStream.Buisnes.ViewModels.MembershipVMs;
using AnimeStream.Buisnes.ViewModels.UserVMs;

namespace AnimeStream.Buisnes.ViewModels.DashboardVMs
{
    public class DashboardVM
    {
        public int UserCount { get; set; }
        public int PremiumCount { get; set; }
        public int AnimeCount { get; set; }
        public int EpisodeCount { get; set; }
        public int CommentCount { get; set; }
        public decimal MonthlyIncome { get; set; }
        public List<UserListVM> LastUsers { get; set; } = new List<UserListVM>();
        public List<PaymentVM> LastPayments { get; set; } = new List<PaymentVM>();
        public List<AnimeListVM> TopAnimes { get; set; } = new List<AnimeListVM>();
    }
}
