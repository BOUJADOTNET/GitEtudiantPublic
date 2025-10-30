using GestionEtudiant.Interfaces;
using GestionEtudiant.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq.Expressions;

namespace GestionEtudiant
{
    /// <summary>
    /// Modern async-first repository implementation with advanced querying capabilities
    /// </summary>
    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        public BaseRepository(DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = context.Set<T>();
        }

        #region Synchronous Methods (Legacy Support)
        public IEnumerable<T> GetAll() => _dbSet.AsNoTracking().ToList();
        public T? GetById(int id) => _dbSet.Find(id);
        public void Add(T entity) 
        { 
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _dbSet.Add(entity); 
        }
        public void Update(T entity) 
        { 
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _dbSet.Update(entity); 
        }
        public void Delete(T entity) 
        { 
            if (entity == null) throw new ArgumentNullException(nameof(entity));
            _dbSet.Remove(entity); 
        }
        public IEnumerable<T> Find(Expression<Func<T, bool>> predicate) => 
            _dbSet.AsNoTracking().Where(predicate).ToList();
        public bool Any(Expression<Func<T, bool>> predicate) => _dbSet.Any(predicate);
        #endregion

        #region Modern Async Methods
        /// <summary>
        /// Asynchronously retrieves all entities with optional tracking
        /// </summary>
        public async Task<IEnumerable<T>> GetAllAsync(bool trackChanges = false, CancellationToken cancellationToken = default)
        {
            var query = trackChanges ? _dbSet : _dbSet.AsNoTracking();
            return await query.ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Asynchronously retrieves entity by ID with optional includes
        /// </summary>
        public async Task<T?> GetByIdAsync(int id, CancellationToken cancellationToken = default, params Expression<Func<T, object>>[] includes)
        {
            var query = _dbSet.AsQueryable();
            
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            
            return await query.FirstOrDefaultAsync(e => EF.Property<int>(e, "Id") == id, cancellationToken);
        }

        /// <summary>
        /// Asynchronously finds entities with advanced filtering and includes
        /// </summary>
        public async Task<IEnumerable<T>> FindAsync(
            Expression<Func<T, bool>> predicate, 
            bool trackChanges = false,
            CancellationToken cancellationToken = default,
            params Expression<Func<T, object>>[] includes)
        {
            var query = trackChanges ? _dbSet : _dbSet.AsNoTracking();
            
            foreach (var include in includes)
            {
                query = query.Include(include);
            }
            
            return await query.Where(predicate).ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Asynchronously gets paginated results with sorting
        /// </summary>
        public async Task<PagedResult<T>> GetPagedAsync<TKey>(
            int pageNumber,
            int pageSize,
            Expression<Func<T, TKey>> orderBy,
            bool ascending = true,
            Expression<Func<T, bool>>? filter = null,
            CancellationToken cancellationToken = default)
        {
            var query = _dbSet.AsNoTracking();
            
            if (filter != null)
                query = query.Where(filter);

            var totalCount = await query.CountAsync(cancellationToken);
            
            query = ascending 
                ? query.OrderBy(orderBy) 
                : query.OrderByDescending(orderBy);
            
            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };
        }

        /// <summary>
        /// Asynchronously checks if any entity matches the predicate
        /// </summary>
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.AnyAsync(predicate, cancellationToken);
        }

        /// <summary>
        /// Asynchronously counts entities matching the predicate
        /// </summary>
        public async Task<int> CountAsync(Expression<Func<T, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            return predicate == null 
                ? await _dbSet.CountAsync(cancellationToken)
                : await _dbSet.CountAsync(predicate, cancellationToken);
        }

        /// <summary>
        /// Asynchronously gets the first entity matching the predicate
        /// </summary>
        public async Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate, CancellationToken cancellationToken = default)
        {
            return await _dbSet.FirstOrDefaultAsync(predicate, cancellationToken);
        }

        /// <summary>
        /// Adds multiple entities in a single operation
        /// </summary>
        public async Task AddRangeAsync(IEnumerable<T> entities, CancellationToken cancellationToken = default)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));
            await _dbSet.AddRangeAsync(entities, cancellationToken);
        }

        /// <summary>
        /// Removes multiple entities in a single operation
        /// </summary>
        public void RemoveRange(IEnumerable<T> entities)
        {
            if (entities == null) throw new ArgumentNullException(nameof(entities));
            _dbSet.RemoveRange(entities);
        }
        #endregion

        #region Advanced Query Methods
        /// <summary>
        /// Executes a raw SQL query and returns entities
        /// </summary>
        public async Task<IEnumerable<T>> FromSqlAsync(string sql, CancellationToken cancellationToken = default, params object[] parameters)
        {
            return await _dbSet.FromSqlRaw(sql, parameters).ToListAsync(cancellationToken);
        }

        /// <summary>
        /// Gets a queryable for advanced operations
        /// </summary>
        public IQueryable<T> GetQueryable(bool trackChanges = false)
        {
            return trackChanges ? _dbSet : _dbSet.AsNoTracking();
        }
        #endregion
    }
}
