using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class WatchHistoryRepository : Repository<WatchHistory>, IWatchHistoryRepositories
    {
        public WatchHistoryRepository(AppDbContext context) : base(context)
        {
        }
    }
}
