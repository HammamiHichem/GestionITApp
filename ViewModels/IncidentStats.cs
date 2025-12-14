using System.Collections.Generic;
using GestionITApp.Models;

namespace GestionITApp.ViewModels
{
    public class IncidentStats
    {
        public Dictionary<string, int> StatusCounts { get; set; } = new();
        public Dictionary<string, int> PriorityCounts { get; set; } = new();

        // ✅ Ajouter la propriété LatestIncidents
        public List<Incident> LatestIncidents { get; set; } = new();
    }
}
