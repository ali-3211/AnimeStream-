using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class PaymentConfiguration : IEntityTypeConfiguration<Payment>
    {
        public void Configure(EntityTypeBuilder<Payment> builder)
        {
            builder.Property(x => x.StripeSessionId).IsRequired().HasMaxLength(200);
            builder.Property(x => x.Amount).HasColumnType("decimal(10,2)");
            builder.HasIndex(x => x.StripeSessionId).IsUnique();

            builder.HasOne(x => x.AppUser)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.AppUserId);

            builder.HasOne(x => x.MembershipPlan)
                .WithMany(x => x.Payments)
                .HasForeignKey(x => x.MembershipPlanId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
