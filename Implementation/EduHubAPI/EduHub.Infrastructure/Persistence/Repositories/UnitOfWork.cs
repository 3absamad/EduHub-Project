using System.Collections.Concurrent;
using EduHub.Application.Persistence;
using Microsoft.EntityFrameworkCore.Storage;

namespace EduHub.Infrastructure.Persistence.Repositories;

/// <summary>Entity Framework Core Unit of Work coordinating repositories and transactions.</summary>
/// <param name="dbContext">The application database context.</param>
public sealed class UnitOfWork(AppDbContext dbContext) : IUnitOfWork, IAsyncDisposable
{
    private readonly ConcurrentDictionary<Type, object> _repositories = new();
    private IDbContextTransaction? _transaction;

    /// <inheritdoc />
    public IGenericRepository<T> Repository<T>() where T : class =>
        (IGenericRepository<T>)_repositories.GetOrAdd(
            typeof(T),
            _ => new GenericRepository<T>(dbContext));

    /// <inheritdoc />
    public Task<int> SaveChangesAsync(CancellationToken ct) =>
        dbContext.SaveChangesAsync(ct);

    /// <inheritdoc />
    public async Task BeginTransactionAsync(CancellationToken ct)
    {
        if (_transaction is null)
            _transaction = await dbContext.Database.BeginTransactionAsync(ct);
    }

    /// <inheritdoc />
    public async Task CommitAsync(CancellationToken ct)
    {
        await dbContext.SaveChangesAsync(ct);

        if (_transaction is not null)
        {
            await _transaction.CommitAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public async Task RollbackAsync(CancellationToken ct)
    {
        if (_transaction is not null)
        {
            await _transaction.RollbackAsync(ct);
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        if (_transaction is not null)
        {
            await _transaction.DisposeAsync();
            _transaction = null;
        }
    }
}
