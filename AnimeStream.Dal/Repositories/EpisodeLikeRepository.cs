using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class EpisodeLikeRepository : Repository<EpisodeLike>, IEpisodeLikeRepositories
    {
        public EpisodeLikeRepository(AppDbContext context) : base(context)
        {
        }
    }
}
