using AnimeStream.Core.Entities;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;

namespace AnimeStream.Dal.Repositories
{
    public class CommentRepository : Repository<Comment>, ICommentRepositories
    {
        public CommentRepository(AppDbContext context) : base(context)
        {
        }
    }
}
