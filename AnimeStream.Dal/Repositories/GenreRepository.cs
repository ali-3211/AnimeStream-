using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class GenreRepository : Repository<Genre>, IGenreRepositories
    {
        public GenreRepository(AppDbContext context) : base(context)
        {
        }
    }
}
