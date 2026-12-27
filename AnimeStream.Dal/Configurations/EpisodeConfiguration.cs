using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class EpisodeConfiguration : IEntityTypeConfiguration<Episode>
    {
        public void Configure(EntityTypeBuilder<Episode> builder)
        {
            builder.Property(x => x.Title).IsRequired().HasMaxLength(150);
            builder.Property(x => x.VideoUrl).IsRequired().HasMaxLength(300);
            builder.Property(x => x.YouTubeId).HasMaxLength(20);
            builder.Property(x => x.ThumbnailUrl).HasMaxLength(300);

            builder.HasIndex(x => new { x.SeasonId, x.EpisodeNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasOne(x => x.Season)
                .WithMany(x => x.Episodes)
                .HasForeignKey(x => x.SeasonId);
        }
    }
}
