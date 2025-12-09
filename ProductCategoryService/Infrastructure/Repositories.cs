using Microsoft.EntityFrameworkCore;
using ProductCategoryService.Domain.Interfaces;

namespace ProductCategoryService.Infrastructure
{
    public class Repositories<T> : IRepository<T> where T : class
    {
        private readonly DbContext _context;
        private readonly DbSet<T> _dbSet;
       
        public Repositories(DbContext context)
        {

            _context = context;
            _dbSet = _context.Set<T>();

        }
        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public async Task DeleteAsync(T entity) => _dbSet.Remove(entity);
        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public async Task<T?> GetByIdAsync(Guid id) => await _dbSet.FindAsync(id);
        public async Task UpdateAsync(T entity) => _dbSet.Update(entity);
    }
}
