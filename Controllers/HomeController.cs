// Fichier : Controllers/HomeController.cs
using Microsoft.AspNetCore.Mvc;
using GestionITApp.Data; // Nécessaire pour ApplicationDbContext
using GestionITApp.Models; // Nécessaire pour IncidentStats
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace GestionITApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context) // Injection du contexte
        {
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            // --- Requête 1: Compte des incidents par Statut ---
            var statusCounts = await _context.Incidents
                .GroupBy(i => i.Statut)
                .Select(g => new { Status = g.Key, Count = g.Count() })
                // Ici, on utilise x.Status, qui correspond à la propriété 'Status' ci-dessus. C'est OK.
                .ToDictionaryAsync(x => x.Status, x => x.Count);

            // --- Requête 2: Compte des incidents par Priorité ---
            var priorityCounts = await _context.Incidents
                .GroupBy(i => i.Priorite)
                .Select(g => new { Priority = g.Key, Count = g.Count() })
                // 🛑 CORRECTION ICI : Changer x.Priorite en x.Priority (pour correspondre au nom ci-dessus)
                .ToDictionaryAsync(x => x.Priority, x => x.Count); 

            var stats = new IncidentStats
            {
                StatusCounts = statusCounts,
                PriorityCounts = priorityCounts
            };

            return View(stats); // Passe les statistiques à la vue
        }
        public IActionResult Privacy()
        {
            return View();
        }
        
        // ... (Autres actions comme Privacy)
    }
}