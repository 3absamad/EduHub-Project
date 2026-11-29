using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Persistence
{
    public partial interface IUnitOfWork
    {
        IGenericRepository<T> Repository<T>() where T : class;   // simple entities need no dedicated repository
        Task<int> SaveChangesAsync(CancellationToken ct);
        Task BeginTransactionAsync(CancellationToken ct);
        Task CommitAsync(CancellationToken ct);                  // SaveChanges + commit
        Task RollbackAsync(CancellationToken ct);
    }
}
