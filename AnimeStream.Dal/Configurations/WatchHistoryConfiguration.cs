using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class WatchHistoryConfiguration : IEntityTypeConfiguration<WatchHistory>
    {
        public void Configure(EntityTypeBuilder<WatchHistory> builder)
        {
            builder.HasKey(x => new { x.AppUserId, x.EpisodeId });
            builder.HasQueryFilter(x => !x.Episode.IsDeleted);

            builder.HasOne(x => x.AppUser)
                .WithMany(x => x.WatchHistories)
                .HasForeignKey(x => x.AppUserId);

            builder.HasOne(x => x.Episode)
                .WithMany()
                .HasForeignKey(x => x.EpisodeId);
        }
    }
}
