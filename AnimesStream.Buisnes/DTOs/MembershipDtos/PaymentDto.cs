using AnimeStream.Core.Enums;

namespace AnimeStream.Buisnes.DTOs.MembershipDtos
{
    public class PaymentDto
    {
        public string UserName { get; set; } = null!;
        public string PlanName { get; set; } = null!;
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
