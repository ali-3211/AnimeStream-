using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class AnimeGenreRepository : Repository<AnimeGenre>, IAnimeGenreRepositories
    {
        public AnimeGenreRepository(AppDbContext context) : base(context)
        {
        }
    }
}
