using GestionEtudiant.Interfaces;
using GestionEtudiant.Repository;
using Microsoft.EntityFrameworkCore.Storage;
using System;

namespace GestionEtudiant
{
    /// <summary>
    /// Enhanced Unit of Work implementation with transaction support and proper disposal
    /// </summary>
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;
        private IDbContextTransaction? _transaction;
        private bool _disposed = false;

        // Repository lazy initialization fields
        private IBaseRepository<Etudiant>? _etudiants;
        private IBaseRepository<Semestre>? _semestres;
        private IBaseRepository<Module>? _modules;
        private IBaseRepository<Filiere>? _filieres;
        private IBaseRepository<Chapitre>? _chapitres;
        private IBaseRepository<Activite>? _activites;
        private IBaseRepository<Question>? _questions;
        private IBaseRepository<Reponse>? _reponses;

        public UnitOfWork(AppDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        #region Repository Properties
        public IBaseRepository<Etudiant> Etudiants => _etudiants ??= new BaseRepository<Etudiant>(_context);
        public IBaseRepository<Semestre> Semestres => _semestres ??= new BaseRepository<Semestre>(_context);
        public IBaseRepository<Module> Modules => _modules ??= new BaseRepository<Module>(_context);
        public IBaseRepository<Filiere> Filieres => _filieres ??= new BaseRepository<Filiere>(_context);
        public IBaseRepository<Chapitre> Chapitres => _chapitres ??= new BaseRepository<Chapitre>(_context);
        public IBaseRepository<Activite> Activites => _activites ??= new BaseRepository<Activite>(_context);
        public IBaseRepository<Question> Questions => _questions ??= new BaseRepository<Question>(_context);
        public IBaseRepository<Reponse> Reponses => _reponses ??= new BaseRepository<Reponse>(_context);
        #endregion

        #region Transaction Methods
        /// <summary>
        /// Synchronously commits all changes to the database
        /// </summary>
        public void Commit()
        {
            try
            {
                _context.SaveChanges();
            }
            catch
            {
                // If we're in a transaction, rollback on error
                if (_transaction != null)
                {
                    _transaction.Rollback();
                }
                throw;
            }
        }

        /// <summary>
        /// Asynchronously commits all changes to the database
        /// </summary>
        public async Task<int> CommitAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _context.SaveChangesAsync(cancellationToken);
            }
            catch
            {
                // If we're in a transaction, rollback on error
                if (_transaction != null)
                {
                    await _transaction.RollbackAsync(cancellationToken);
                }
                throw;
            }
        }

        /// <summary>
        /// Begins a new database transaction
        /// </summary>
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction != null)
            {
                throw new InvalidOperationException("A transaction is already in progress.");
            }

            _transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        }

        /// <summary>
        /// Commits the current transaction
        /// </summary>
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("No transaction is in progress.");
            }

            try
            {
                await _context.SaveChangesAsync(cancellationToken);
                await _transaction.CommitAsync(cancellationToken);
            }
            catch
            {
                await _transaction.RollbackAsync(cancellationToken);
                throw;
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }

        /// <summary>
        /// Rolls back the current transaction
        /// </summary>
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            if (_transaction == null)
            {
                throw new InvalidOperationException("No transaction is in progress.");
            }

            try
            {
                await _transaction.RollbackAsync(cancellationToken);
            }
            finally
            {
                await _transaction.DisposeAsync();
                _transaction = null;
            }
        }
        #endregion

        #region IDisposable Implementation
        /// <summary>
        /// Disposes the Unit of Work and its resources
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed && disposing)
            {
                _transaction?.Dispose();
                _context?.Dispose();
                _disposed = true;
            }
        }
        #endregion
    }
}
