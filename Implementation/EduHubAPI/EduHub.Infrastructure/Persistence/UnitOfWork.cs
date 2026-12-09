
using EduHub.Application.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace EduHub.Infrastructure.Persistence
{
    /// <summary>Coordinates repositories and database transactions.</summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        private IDbContextTransaction? _transaction;

        private readonly Dictionary<Type, object> _repositories = new();

        /// <summary>Initializes a unit of work using the specified database context.</summary>
        /// <param name="context">The database context.</param>
        public UnitOfWork(AppDbContext context)
        {
            _context = context;
        }

        /// <inheritdoc />
        public IGenericRepository<T> Repository<T>() where T : class
        {
            if (!_repositories.ContainsKey(typeof(T)))
            {
                _repositories[typeof(T)] = new GenericRepository<T>(_context);
            }

            return (IGenericRepository<T>)_repositories[typeof(T)];
        }

        /// <inheritdoc />
        public async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            return await _context.SaveChangesAsync(ct);
        }

        /// <inheritdoc />
        public async Task BeginTransactionAsync(CancellationToken ct)
        {
            _transaction = await _context.Database.BeginTransactionAsync(ct);
        }

        /// <inheritdoc />
        public async Task CommitAsync(CancellationToken ct)
        {
            await _context.SaveChangesAsync(ct);

            if (_transaction != null)
            {
                await _transaction.CommitAsync(ct);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <inheritdoc />
        public async Task RollbackAsync(CancellationToken ct)
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync(ct);
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
    }
}
