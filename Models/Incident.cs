using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace GestionITApp.Models
{
    public class Incident
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Titre de l'incident")]
        public string Titre { get; set; }

        [Required]
        [Display(Name = "Description détaillée")]
        public string Description { get; set; }

        [Required]
        [Display(Name = "Date de déclaration")]
        // Changé la valeur par défaut pour accepter la date fournie par le Service Worker
        public DateTime DateDeclaration { get; set; } 

        [Display(Name = "Date de résolution")]
        public DateTime? DateResolution { get; set; }

        [Required]
        [Display(Name = "Priorité")]
        public string Priorite { get; set; }

        [Required]
        [Display(Name = "Statut")]
        public string Statut { get; set; }

        // --- Clé étrangère Déclarant (Requis) ---
        [Required]
        public string DeclarantId { get; set; }
        [ForeignKey("DeclarantId")]
        public ApplicationUser Declarant { get; set; } 
        
        // --- Clé étrangère Technicien Affecté (Optionnel) ---
        public string? TechnicienAffecteId { get; set; } 
        [ForeignKey("TechnicienAffecteId")]
        public ApplicationUser? TechnicienAffecte { get; set; } 
    }
}