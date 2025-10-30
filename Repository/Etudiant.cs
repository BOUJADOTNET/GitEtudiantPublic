using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace GestionEtudiant.Repository
{
    /// <summary>
    /// Enhanced Student entity with validation and additional properties
    /// </summary>
    public class Etudiant
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Nom { get; set; } = null!;
        
        [Required]
        [StringLength(100)]
        public string Prenom { get; set; } = null!;
        
        [EmailAddress]
        [StringLength(255)]
        public string? Email { get; set; }
        
        [Phone]
        [StringLength(20)]
        public string? Telephone { get; set; }
        
        public DateTime? DateNaissance { get; set; }
        
        [StringLength(500)]
        public string? Adresse { get; set; }

        // Audit properties (optional for backward compatibility)
        public DateTime? CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Relation Many-to-Many avec Module
        [JsonIgnore]
        public List<Module> Modules { get; set; } = new List<Module>();
        
        [JsonIgnore]
        public List<Activite> Activites { get; set; } = new List<Activite>();
    }
}