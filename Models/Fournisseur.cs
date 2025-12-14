// Fichier : Models/Fournisseur.cs
using System.ComponentModel.DataAnnotations;

namespace GestionITApp.Models
{
    public class Fournisseur
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        [Display(Name = "Nom de la société")]
        public string NomSociete { get; set; }

        [Display(Name = "Contact principal")]
        public string ContactPrincipal { get; set; }

        [EmailAddress]
        public string Email { get; set; }

        [Phone]
        public string Telephone { get; set; }

        [Display(Name = "Détails du Contrat")]
        public string DetailsContrat { get; set; }

        [Display(Name = "Date de Renouvellement")]
        public DateTime? DateRenouvellement { get; set; }
    }
}