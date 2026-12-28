using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class SeasonRepository : Repository<Season>, ISeasonRepositories
    {
        public SeasonRepository(AppDbContext context) : base(context)
        {
        }
    }
}
