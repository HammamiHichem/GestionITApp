using Microsoft.AspNetCore.Mvc;
using GestionITApp.Data;
using GestionITApp.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;
using System.Linq;

namespace GestionITApp.Controllers
{
    [Route("api/sync")] 
    [ApiController]
    public class SyncApiController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public SyncApiController(ApplicationDbContext context)
        {
            _context = context;
        }

        // POST /api/sync/tasks
        [HttpPost("tasks")] 
        // ➡️ On utilise IncidentSyncModel pour recevoir les champs PWA (LocalId)
        public async Task<IActionResult> SyncTasks([FromBody] List<IncidentSyncModel> tasksToSync)
        {
            if (tasksToSync == null || !tasksToSync.Any())
            {
                return NoContent();
            }

            // ⚠️ Liste cruciale : stocke les LocalId des incidents sauvés avec succès
            var syncedLocalIds = new List<string>();

            foreach (var taskData in tasksToSync)
            {
                if (string.IsNullOrEmpty(taskData.DeclarantId))
                {
                    continue; 
                }

                try
                {
                    // Mappe le modèle de synchronisation à votre modèle de base de données (Incident)
                    var incident = new Incident
                    {
                        Titre = taskData.Titre,
                        Description = taskData.Description,
                        Priorite = taskData.Priorite, 
                        DeclarantId = taskData.DeclarantId,
                        TechnicienAffecteId = taskData.TechnicienAffecteId, // ⬅️ Ajouté
                        
                        // ⚠️ Utilisez la date générée par le client pour la fidélité
                        DateDeclaration = taskData.DateCreation, 
                        Statut = "Ouvert" 
                    };
                    
                    _context.Incidents.Add(incident);
                    
                    // Ajouter le LocalId à la liste de succès AVANT SaveChangesAsync
                    // Si SaveChangesAsync échoue, nous n'aurons pas besoin de le retirer de la liste ici.
                    syncedLocalIds.Add(taskData.LocalId);
                }
                catch (Exception ex)
                {
                    // Journaliser l'erreur pour le débogage et ignorer cet incident pour la suite
                    Console.WriteLine($"[Sync API Error] Incident LocalId {taskData.LocalId} failed to prepare: {ex.Message}");
                    // Nous devons retirer cet LocalId si nous l'avons ajouté par anticipation
                    syncedLocalIds.Remove(taskData.LocalId);
                }
            }

            // Sauvegarde de tous les incidents valides en une seule transaction BDD
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                // Si SaveChangesAsync échoue ici, il se peut que certains incidents aient échoué
                // Pour simplifier le PWA, le Service Worker gérera la nouvelle tentative.
                Console.WriteLine($"[Sync API Error] SaveChangesAsync failed: {ex.Message}");
                // On renvoie un 500 pour que le Service Worker sache que la tentative a échoué.
                return StatusCode(500, new { SyncedIds = new List<string>(), Error = ex.Message });
            }
            
            // ⚠️ Retourne la liste des LocalId synchronisés pour informer le Service Worker 
            // Ce retour est CRUCIAL pour que le Service Worker sache QUOI supprimer d'IndexedDB.
            return Ok(new { SyncedIds = syncedLocalIds }); 
        }
    }
}