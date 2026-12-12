
using EduHub.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence
{
    /// <summary>Provides generic Entity Framework Core persistence operations.</summary>
    /// <typeparam name="T">The entity type.</typeparam>
    public class GenericRepository<T> : IGenericRepository<T>
        where T : class
    {
        private readonly AppDbContext _context;
        private readonly DbSet<T> _dbSet;

        /// <summary>Initializes a repository using the specified database context.</summary>
        /// <param name="context">The database context.</param>
        public GenericRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        /// <inheritdoc />
        public async Task<T?> GetByIdAsync(object id, CancellationToken ct)
        {
            return await _dbSet.FindAsync(new[] { id }, ct);
        }

        /// <inheritdoc />
        public IQueryable<T> Query()
        {
            return _dbSet.AsNoTracking();
        }

        /// <inheritdoc />
        public async Task AddAsync(T entity, CancellationToken ct)
        {
            await _dbSet.AddAsync(entity, ct);
        }

        /// <inheritdoc />
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }

        /// <inheritdoc />
        public void Remove(T entity)
        {
            _dbSet.Remove(entity);
        }
    }
}
