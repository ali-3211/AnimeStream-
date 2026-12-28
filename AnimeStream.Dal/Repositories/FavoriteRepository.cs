using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class FavoriteRepository : Repository<Favorite>, IFavoriteRepositories
    {
        public FavoriteRepository(AppDbContext context) : base(context)
        {
        }
    }
}
