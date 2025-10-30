using GestionEtudiant.Repository;

namespace GestionEtudiant.Interfaces
{
    /// <summary>
    /// Unit of Work pattern interface with async support for transaction management
    /// </summary>
    public interface IUnitOfWork : IDisposable
    {
        #region Repository Properties
        IBaseRepository<Etudiant> Etudiants { get; }
        IBaseRepository<Semestre> Semestres { get; }
        IBaseRepository<Module> Modules { get; }
        IBaseRepository<Filiere> Filieres { get; }
        IBaseRepository<Chapitre> Chapitres { get; }
        IBaseRepository<Activite> Activites { get; }
        IBaseRepository<Question> Questions { get; }
        IBaseRepository<Reponse> Reponses { get; }
        #endregion

        #region Transaction Methods
        /// <summary>
        /// Synchronously commits all changes to the database
        /// </summary>
        void Commit();

        /// <summary>
        /// Asynchronously commits all changes to the database
        /// </summary>
        Task<int> CommitAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Begins a new database transaction
        /// </summary>
        Task BeginTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Commits the current transaction
        /// </summary>
        Task CommitTransactionAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Rolls back the current transaction
        /// </summary>
        Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
        #endregion
    }
}
