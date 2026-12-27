using AnimeStream.Core.Entities.Common;
using AnimeStream.Core.Enums;

namespace AnimeStream.Core.Entities
{
    public class Payment : BaseEntity
    {
        public string StripeSessionId { get; set; } = null!;
        public decimal Amount { get; set; }
        public PaymentStatus Status { get; set; } = PaymentStatus.Pending;
        public DateTime? PaidAt { get; set; }

        public string AppUserId { get; set; } = null!;
        public AppUser AppUser { get; set; } = null!;

        public int MembershipPlanId { get; set; }
        public MembershipPlan MembershipPlan { get; set; } = null!;
    }
}
