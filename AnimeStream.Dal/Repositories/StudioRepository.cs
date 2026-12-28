using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class StudioRepository : Repository<Studio>, IStudioRepositories
    {
        public StudioRepository(AppDbContext context) : base(context)
        {
        }
    }
}
