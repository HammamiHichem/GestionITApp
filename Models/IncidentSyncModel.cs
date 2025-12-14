using System;
using System.ComponentModel.DataAnnotations;

namespace GestionITApp.Models
{
    // Ce modèle sert uniquement à recevoir les données du Service Worker
    public class IncidentSyncModel
    {
        // Champ crucial : l'ID local que le Service Worker doit connaître
        [Required]
        public string LocalId { get; set; } 

        public string? Status { get; set; } // Devrait toujours être 'pending' lors de la réception

        // Les champs de données de l'Incident
        [Required]
        public string Titre { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Priorite { get; set; }

        // C'est le DateCreation du JSON qui est stocké localement
        public DateTime DateCreation { get; set; } 
        
        [Required]
        public string DeclarantId { get; set; }

        public string? TechnicienAffecteId { get; set; }
    }
}