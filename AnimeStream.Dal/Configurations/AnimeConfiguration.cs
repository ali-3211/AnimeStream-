using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class AnimeConfiguration : IEntityTypeConfiguration<Anime>
    {
        public void Configure(EntityTypeBuilder<Anime> builder)
        {
            builder.Property(x => x.Title).IsRequired().HasMaxLength(150);
            builder.Property(x => x.Description).IsRequired().HasMaxLength(2000);
            builder.Property(x => x.PosterUrl).IsRequired().HasMaxLength(300);
            builder.Property(x => x.BannerUrl).HasMaxLength(300);
            builder.Property(x => x.TrailerId).HasMaxLength(20);
            builder.Property(x => x.Color).IsRequired().HasMaxLength(7).HasDefaultValue("#ff2b4e");

            builder.HasIndex(x => x.Title);
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasOne(x => x.Studio)
                .WithMany(x => x.Animes)
                .HasForeignKey(x => x.StudioId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
