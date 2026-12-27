using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class EpisodeLikeConfiguration : IEntityTypeConfiguration<EpisodeLike>
    {
        public void Configure(EntityTypeBuilder<EpisodeLike> builder)
        {
            builder.HasKey(x => new { x.AppUserId, x.EpisodeId });
            builder.HasQueryFilter(x => !x.Episode.IsDeleted);

            builder.HasOne(x => x.AppUser)
                .WithMany(x => x.EpisodeLikes)
                .HasForeignKey(x => x.AppUserId);

            builder.HasOne(x => x.Episode)
                .WithMany(x => x.Likes)
                .HasForeignKey(x => x.EpisodeId);
        }
    }
}
