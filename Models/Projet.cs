// Fichier : Models/Projet.cs
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace GestionITApp.Models
{
    public class Projet
    {
        [Key]
        public int Id { get; set; }

        [Required(ErrorMessage = "Le nom du projet est obligatoire.")]
        [StringLength(150)]
        [Display(Name = "Nom du Projet")]
        public string Nom { get; set; }

        [Display(Name = "Description")]
        public string Description { get; set; }

        [Required(ErrorMessage = "La date de début est obligatoire.")]
        [DataType(DataType.Date)] // 👈 Ajouté
        [Display(Name = "Date de Début")]
        public DateTime DateDebut { get; set; }

        [DataType(DataType.Date)] // 👈 Ajouté
        [Display(Name = "Date de Fin Estimée")]
        public DateTime? DateFinEstimee { get; set; } // Reste nullable

        [Required(ErrorMessage = "Le statut est obligatoire.")]
        [Display(Name = "Statut")]
        public string Statut { get; set; } 

        [Required(ErrorMessage = "Un chef de projet doit être sélectionné.")]
        [Display(Name = "Chef de Projet")]
        public string ChefProjetId { get; set; }
        
        [ForeignKey("ChefProjetId")]
        public ApplicationUser ChefProjet { get; set; }
    }
}