using System.Linq.Expressions;

namespace AnimeStream.Core.Repositories
{
    public interface IRepository<T> where T : class, new()
    {
        IQueryable<T> GetAll(Expression<Func<T, bool>>? expression = null);
        Task<T?> GetAsync(Expression<Func<T, bool>> expression, params string[] includes);
        Task<bool> AnyAsync(Expression<Func<T, bool>> expression);
        Task<int> CountAsync(Expression<Func<T, bool>>? expression = null);
        Task AddAsync(T entity);
        void Delete(T entity);
        Task SaveAsync();
    }
}
