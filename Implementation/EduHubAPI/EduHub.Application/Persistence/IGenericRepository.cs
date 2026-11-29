using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Persistence
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(object id, CancellationToken ct);
        IQueryable<T> Query();                                   // read-only (AsNoTracking)
        Task AddAsync(T entity, CancellationToken ct);
        void Update(T entity);
        void Remove(T entity);
    }
}
