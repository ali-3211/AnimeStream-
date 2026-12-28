namespace AnimeStream.Buisnes.DTOs.MembershipDtos
{
    public class MembershipDto
    {
        public List<PlanDto> Plans { get; set; } = new List<PlanDto>();
        public DateTime? PremiumUntil { get; set; }

        public bool IsPremium => PremiumUntil > DateTime.UtcNow;
    }
}
