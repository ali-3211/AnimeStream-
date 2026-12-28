using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class AnimeRepository : Repository<Anime>, IAnimeRepositories
    {
        public AnimeRepository(AppDbContext context) : base(context)
        {
        }
    }
}
