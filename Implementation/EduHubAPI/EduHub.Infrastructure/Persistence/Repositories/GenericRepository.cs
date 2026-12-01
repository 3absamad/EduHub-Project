using EduHub.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence.Repositories;

/// <summary>Entity Framework Core generic repository implementation.</summary>
/// <typeparam name="T">The entity type.</typeparam>
public class GenericRepository<T>(AppDbContext dbContext) : IGenericRepository<T> where T : class
{
    private readonly DbSet<T> _dbSet = dbContext.Set<T>();

    /// <inheritdoc />
    public async Task<T?> GetByIdAsync(object id, CancellationToken ct) =>
        await _dbSet.FindAsync([id], ct);

    /// <inheritdoc />
    public IQueryable<T> Query() =>
        _dbSet.AsNoTracking();

    /// <inheritdoc />
    public async Task AddAsync(T entity, CancellationToken ct) =>
        await _dbSet.AddAsync(entity, ct);

    /// <inheritdoc />
    public void Update(T entity) =>
        _dbSet.Update(entity);

    /// <inheritdoc />
    public void Remove(T entity) =>
        _dbSet.Remove(entity);
}
