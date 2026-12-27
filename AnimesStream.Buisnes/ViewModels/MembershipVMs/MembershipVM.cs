namespace AnimeStream.Buisnes.ViewModels.MembershipVMs
{
    public class MembershipVM
    {
        public List<PlanVM> Plans { get; set; } = new List<PlanVM>();
        public DateTime? PremiumUntil { get; set; }

        public bool IsPremium => PremiumUntil > DateTime.UtcNow;
    }
}
