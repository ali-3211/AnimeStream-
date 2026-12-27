using AnimeStream.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AnimeStream.Dal.Configurations
{
    public class AnimeGenreConfiguration : IEntityTypeConfiguration<AnimeGenre>
    {
        public void Configure(EntityTypeBuilder<AnimeGenre> builder)
        {
            builder.HasKey(x => new { x.AnimeId, x.GenreId });
            builder.HasQueryFilter(x => !x.Anime.IsDeleted && !x.Genre.IsDeleted);

            builder.HasOne(x => x.Anime)
                .WithMany(x => x.AnimeGenres)
                .HasForeignKey(x => x.AnimeId);

            builder.HasOne(x => x.Genre)
                .WithMany(x => x.AnimeGenres)
                .HasForeignKey(x => x.GenreId);
        }
    }
}
