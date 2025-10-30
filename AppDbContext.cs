using GestionEtudiant.Repository;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Reflection;

namespace GestionEtudiant
{
    /// <summary>
    /// Enhanced AppDbContext with modern EF Core patterns and conventions
    /// </summary>
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) 
        {
            // Configure change tracking behavior for better performance
            ChangeTracker.LazyLoadingEnabled = false;
            ChangeTracker.AutoDetectChangesEnabled = true;
            ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.TrackAll;
        }

        #region DbSets - Matching existing database schema
        public DbSet<Etudiant> Etudiants => Set<Etudiant>();
        public DbSet<Semestre> Semestres => Set<Semestre>();
        public DbSet<GestionEtudiant.Repository.Module> Modules => Set<GestionEtudiant.Repository.Module>();
        public DbSet<Filiere> Filieres => Set<Filiere>();
        public DbSet<Chapitre> Chapitres => Set<Chapitre>();
        public DbSet<Activite> Activites => Set<Activite>();
        public DbSet<Question> Questions => Set<Question>();
        public DbSet<Reponse> Reponses => Set<Reponse>();
        #endregion

        /// <summary>
        /// Configure entity relationships and database constraints
        /// </summary>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Apply all entity configurations from the current assembly
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());
            
            // Configure global conventions
            ConfigureGlobalConventions(modelBuilder);
            
            // Configure specific entity relationships
            ConfigureEntityRelationships(modelBuilder);
            
            // Configure indexes for performance
            ConfigureIndexes(modelBuilder);
            
            base.OnModelCreating(modelBuilder);
        }

        /// <summary>
        /// Configure global naming and behavior conventions
        /// </summary>
        private static void ConfigureGlobalConventions(ModelBuilder modelBuilder)
        {
            // Configure decimal precision globally
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(decimal) || property.ClrType == typeof(decimal?))
                    {
                        property.SetPrecision(18);
                        property.SetScale(2);
                    }
                }
            }
            
            // Configure string length defaults
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.ClrType == typeof(string) && property.GetMaxLength() == null)
                    {
                        property.SetMaxLength(255); // Default string length
                    }
                }
            }
        }

        /// <summary>
        /// Configure entity relationships with modern fluent API approach
        /// </summary>
        private static void ConfigureEntityRelationships(ModelBuilder modelBuilder)
        {
            // Question-Answer one-to-one relationship
            modelBuilder.Entity<Question>()
                .HasOne(q => q.Reponse)
                .WithOne(r => r.Question)
                .HasForeignKey<Reponse>(r => r.QuestionId)
                .OnDelete(DeleteBehavior.Cascade);
        }

        /// <summary>
        /// Configure database indexes for optimal query performance
        /// </summary>
        private static void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Add indexes for better join performance
            modelBuilder.Entity<Question>()
                .HasIndex(q => q.ActiviteId)
                .HasDatabaseName("IX_Questions_Activity");
            
            // TODO: Add Email index after adding Email column with migration:
            // modelBuilder.Entity<Etudiant>()
            //     .HasIndex(e => e.Email)
            //     .IsUnique()
            //     .HasDatabaseName("IX_Etudiants_Email");
        }

        /// <summary>
        /// Override SaveChanges to add auditing capabilities
        /// </summary>
        public override int SaveChanges()
        {
            AddTimestamps();
            return base.SaveChanges();
        }

        /// <summary>
        /// Override SaveChangesAsync to add auditing capabilities
        /// </summary>
        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            AddTimestamps();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Automatically add timestamps to entities that implement auditing interfaces
        /// </summary>
        private void AddTimestamps()
        {
            var entities = ChangeTracker.Entries()
                .Where(x => x.State == EntityState.Added || x.State == EntityState.Modified);

            foreach (var entity in entities)
            {
                var now = DateTime.UtcNow;

                if (entity.State == EntityState.Added)
                {
                    if (entity.Entity.GetType().GetProperty("CreatedAt") != null)
                    {
                        entity.Property("CreatedAt").CurrentValue = now;
                    }
                }

                if (entity.Entity.GetType().GetProperty("UpdatedAt") != null)
                {
                    entity.Property("UpdatedAt").CurrentValue = now;
                }
            }
        }
    }
}
