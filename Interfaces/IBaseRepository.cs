using GestionEtudiant.Repository;
using GestionEtudiant.Models;
using System.Linq.Expressions;

namespace GestionEtudiant.Interfaces
{
    /// <summary>
    /// Modern repository interface supporting both synchronous and asynchronous operations
    /// </summary>
    public interface IBaseRepository<T> where T : class
    {
        #region Synchronous Methods (Legacy Support)
        IEnumerable<T> GetAll();
        T? GetById(int id);
        void Add(T entity);
        void Update(T entity);
        void Delete(T entity);
        IEnumerable<T> Find(Expression<Func<T, bool>> predicate);
        bool Any(Expression<Func<T, bool>> predicate);
        #endregion

        #region Modern Async Methods
        /// <summary>
        /// Asynchronously retrieves all entities with optional tracking
        /// </summary>
        Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously retrieves entity by ID with optional includes
        /// </summary>
        Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes);

        /// <summary>
        /// Asynchronously finds entities with advanced filtering and includes
        /// </summary>
        Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> predicate, 
            bool trackChanges = false,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes);

        /// <summary>
        /// Asynchronously gets paginated results with sorting
        /// </summary>
        Task<PagedResult<T>> GetPagedAsync<TKey>(
            int pageNumber,
            int pageSize,
            Expression<Func<T, TKey>> orderBy,
            bool ascending = true,
            Expression<Func<T, bool>>? filter = null,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously checks if any entity matches the predicate
        /// </summary>
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously counts entities matching the predicate
        /// </summary>
        Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default);

        /// <summary>
        /// Asynchronously gets the first entity matching the predicate
        /// </summary>
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default);

        /// <summary>
        /// Adds multiple entities in a single operation
        /// </summary>
        Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default);

        /// <summary>
        /// Removes multiple entities in a single operation
        /// </summary>
        void RemoveRange(IEnumerable<T> entities);
        #endregion

        #region Advanced Query Methods
        /// <summary>
        /// Executes a raw SQL query and returns entities
        /// </summary>
        Task<IEnumerable<T>> FromSqlAsync(string sql, CancellationToken cancellationToken = default, params object[] parameters);

        /// <summary>
        /// Gets a queryable for advanced operations
        /// </summary>
        IQueryable<T> GetQueryable(bool trackChanges = false);
        #endregion
    }
}