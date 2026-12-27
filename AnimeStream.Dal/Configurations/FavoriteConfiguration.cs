using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class FavoriteConfiguration : IEntityTypeConfiguration<Favorite>
    {
        public void Configure(EntityTypeBuilder<Favorite> builder)
        {
            builder.HasKey(x => new { x.AppUserId, x.AnimeId });
            builder.HasQueryFilter(x => !x.Anime.IsDeleted);

            builder.HasOne(x => x.AppUser)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.AppUserId);

            builder.HasOne(x => x.Anime)
                .WithMany(x => x.Favorites)
                .HasForeignKey(x => x.AnimeId);
        }
    }
}
