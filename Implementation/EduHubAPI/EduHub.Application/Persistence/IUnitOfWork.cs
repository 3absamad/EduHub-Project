using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Persistence
{
    /// <summary>Coordinates repository access and database transactions.</summary>
    public partial interface IUnitOfWork
    {
        /// <summary>Gets a generic repository for an entity type.</summary>
        /// <typeparam name="T">The entity type.</typeparam>
        IGenericRepository<T> Repository<T>() where T : class;   // simple entities need no dedicated repository
        /// <summary>Persists pending changes.</summary>
        Task<int> SaveChangesAsync(CancellationToken ct);
        /// <summary>Begins a database transaction.</summary>
        Task BeginTransactionAsync(CancellationToken ct);
        /// <summary>Persists pending changes and commits the transaction.</summary>
        Task CommitAsync(CancellationToken ct);                  // SaveChanges + commit
        /// <summary>Rolls back the current transaction.</summary>
        Task RollbackAsync(CancellationToken ct);
    }
}
