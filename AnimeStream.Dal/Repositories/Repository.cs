using AnimeStream.Core.Entities.Common;
using AnimeStream.Core.Repositories;
using AnimeStream.Dal.Context;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace AnimeStream.Dal.Repositories
{
    public class Repository<T> : IRepository<T> where T : class, new()
    {
        protected readonly AppDbContext _context;
        protected readonly DbSet<T> _table;

        public Repository(AppDbContext context)
        {
            _context = context;
            _table = context.Set<T>();
        }

        public IQueryable<T> GetAll(Expression<Func<T, bool>>? expression = null)
        {
            if (expression == null)
                return _table;

            return _table.Where(expression);
        }

        public async Task<T?> GetAsync(Expression<Func<T, bool>> expression, params string[] includes)
        {
            IQueryable<T> query = _table;

            foreach (var include in includes)
                query = query.Include(include);

            return await query.FirstOrDefaultAsync(expression);
        }

        public async Task<bool> AnyAsync(Expression<Func<T, bool>> expression)
        {
            return await _table.AnyAsync(expression);
        }

        public async Task<int> CountAsync(Expression<Func<T, bool>>? expression = null)
        {
            return await GetAll(expression).CountAsync();
        }

        public async Task AddAsync(T entity)
        {
            await _table.AddAsync(entity);
        }

        public void Delete(T entity)
        {
            if (entity is BaseEntity item)
                item.IsDeleted = true;
            else
                _table.Remove(entity);
        }

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
