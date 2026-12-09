using System;
using System.Collections.Generic;
using System.Text;

namespace EduHub.Application.Persistence
{
    /// <summary>Provides generic persistence operations for an entity type.</summary>
    /// <typeparam name="T">The entity type.</typeparam>
    public interface IGenericRepository<T> where T : class
    {
        /// <summary>Gets an entity by its identifier.</summary>
        /// <param name="id">The entity identifier.</param><param name="ct">A cancellation token.</param>
        Task<T?> GetByIdAsync(object id, CancellationToken ct);
        /// <summary>Gets a queryable view of the entities.</summary>
        IQueryable<T> Query();                                   // read-only (AsNoTracking)
        /// <summary>Adds an entity to the persistence context.</summary>
        /// <param name="entity">The entity to add.</param><param name="ct">A cancellation token.</param>
        Task AddAsync(T entity, CancellationToken ct);
        /// <summary>Marks an entity as modified.</summary>
        void Update(T entity);
        /// <summary>Marks an entity for removal.</summary>
        void Remove(T entity);
    }
}
