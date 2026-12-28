using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class EpisodeRepository : Repository<Episode>, IEpisodeRepositories
    {
        public EpisodeRepository(AppDbContext context) : base(context)
        {
        }
    }
}
