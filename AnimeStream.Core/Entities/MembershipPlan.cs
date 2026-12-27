using AnimeStream.Core.Entities.Common;

namespace AnimeStream.Core.Entities
{
    public class MembershipPlan : BaseEntity
    {
        public string Name { get; set; } = null!;
        public string Description { get; set; } = null!;
        public decimal Price { get; set; }
        public int DurationDays { get; set; }

        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
