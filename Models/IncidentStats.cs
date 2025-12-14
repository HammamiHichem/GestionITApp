// Fichier : Models/IncidentStats.cs

using System.Collections.Generic;

namespace GestionITApp.Models
{
    public class IncidentStats
    {
        // Dictionnaire pour stocker le compte (int) par Statut (string)
        public Dictionary<string, int> StatusCounts { get; set; } = new Dictionary<string, int>();
        
        // Dictionnaire pour stocker le compte (int) par Priorité (string)
        public Dictionary<string, int> PriorityCounts { get; set; } = new Dictionary<string, int>();
    }
}