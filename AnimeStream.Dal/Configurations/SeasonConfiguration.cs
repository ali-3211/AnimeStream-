using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class SeasonConfiguration : IEntityTypeConfiguration<Season>
    {
        public void Configure(EntityTypeBuilder<Season> builder)
        {
            builder.Property(x => x.Title).HasMaxLength(150);
            builder.HasIndex(x => new { x.AnimeId, x.SeasonNumber }).IsUnique().HasFilter("[IsDeleted] = 0");
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasOne(x => x.Anime)
                .WithMany(x => x.Seasons)
                .HasForeignKey(x => x.AnimeId);
        }
    }
}
