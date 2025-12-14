// Fichier : Controllers/IncidentsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration; 
using GestionITApp.Data;
using GestionITApp.Models;
using GestionITApp.Services; 
using System.Linq;
using System.Threading.Tasks;
using System;

namespace GestionITApp.Controllers
{
    [Authorize]
    public class IncidentsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<IncidentsController> _logger;
        private readonly IEmailSender _emailSender;
        private readonly IConfiguration _configuration;
        private readonly RoleManager<IdentityRole> _roleManager; // ⬅️ AJOUTÉ pour l'attribution de rôle

        // -----------------------------------------------------
        // CONSTRUCTEUR (Injection de dépendances)
        // -----------------------------------------------------
        public IncidentsController(
            ApplicationDbContext context, 
            UserManager<ApplicationUser> userManager, 
            ILogger<IncidentsController> logger,
            IEmailSender emailSender,
            IConfiguration configuration,
            RoleManager<IdentityRole> roleManager) // ⬅️ Le RoleManager est injecté ici
        {
            _context = context;
            _userManager = userManager;
            _logger = logger;
            _emailSender = emailSender;
            _configuration = configuration;
            _roleManager = roleManager; // Affectation

            // ⚠️ APPEL TEMPORAIRE : Exécutez cette méthode une fois pour donner le rôle.
            // Après le succès, vous DEVRIEZ commenter ou retirer cette ligne.
            EnsureAdminUserRole().Wait();
        }

        // -----------------------------------------------------
        // Méthode TEMPORAIRE pour s'assurer que l'utilisateur a le rôle Admin
        // -----------------------------------------------------
        private async Task EnsureAdminUserRole()
        {
            string adminRoleName = "Admin";
            string adminEmail = "hichemhammami76@gmail.com"; 
            
            // 1. Assurez-vous que le rôle existe
            if (!await _roleManager.RoleExistsAsync(adminRoleName))
            {
                await _roleManager.CreateAsync(new IdentityRole(adminRoleName));
            }
            
            // 2. Trouvez l'utilisateur
            var adminUser = await _userManager.FindByEmailAsync(adminEmail);
            
            if (adminUser != null)
            {
                // 3. Ajoutez-le au rôle s'il n'y est pas
                if (!await _userManager.IsInRoleAsync(adminUser, adminRoleName))
                {
                    await _userManager.AddToRoleAsync(adminUser, adminRoleName);
                    _logger.LogInformation($"Rôle '{adminRoleName}' attribué à l'utilisateur {adminEmail}.");
                }
            }
        }

        // --- Fonction d'aide pour peupler la liste des techniciens ---
        private void PopulateTechniciansViewBag(string selectedUserId = null)
        {
            var users = _userManager.Users.OrderBy(u => u.Nom).ToList();
            
            var techniciansList = users.Select(u => new 
            { 
                Value = u.Id, 
                Text = $"{u.Prenom} {u.Nom} ({u.Email})" 
            }).ToList();

            ViewBag.Techniciens = new SelectList(techniciansList, "Value", "Text", selectedUserId);
        }

        // GET: Incidents
        public async Task<IActionResult> Index()
        {
            var incidents = _context.Incidents
                                             .Include(i => i.Declarant)
                                             .Include(i => i.TechnicienAffecte)
                                             .OrderByDescending(i => i.DateDeclaration);
            
            return View(await incidents.ToListAsync());
        }

        // GET: Incidents/Create
        public IActionResult Create()
        {
            PopulateTechniciansViewBag(); 
            return View();
        }

        // POST: Incidents/Create 
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Titre,Description,Priorite,TechnicienAffecteId")] Incident incident)
        {
            var user = await _userManager.GetUserAsync(User);
            
            if (user != null)
            {
                incident.DeclarantId = user.Id; 
                incident.DateDeclaration = DateTime.Now;
                incident.Statut = "Ouvert"; 

                ModelState.Remove("DeclarantId"); 
                ModelState.Remove("Statut");
                ModelState.Remove("DateDeclaration");
                ModelState.Remove("Declarant"); 
                ModelState.Remove("TechnicienAffecte"); 
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Erreur: Utilisateur non identifié. Veuillez vous reconnecter.");
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Add(incident);
                    await _context.SaveChangesAsync();
                    
                    try
                    {
                        var adminEmail = _configuration["SmtpSettings:AdminRecipient"];
                        var subject = $"[INCIDENT N°{incident.Id}] {incident.Titre}";
                        var messageBody = $@"
                            <h2>Nouvel Incident Déclaré</h2>
                            <p>L'incident suivant a été créé :</p>
                            <ul>
                                <li><strong>ID:</strong> {incident.Id}</li>
                                <li><strong>Déclarant:</strong> {user.UserName} ({user.Email})</li>
                                <li><strong>Titre:</strong> {incident.Titre}</li>
                                <li><strong>Priorité:</strong> {incident.Priorite}</li>
                                <li><strong>Description:</strong> {incident.Description}</li>
                            </ul>
                            <p>Veuillez prendre les mesures nécessaires.</p>
                        ";
                        
                        if (!string.IsNullOrEmpty(adminEmail))
                        {
                            await _emailSender.SendEmailAsync(adminEmail, subject, messageBody);
                        }
                        else
                        {
                            _logger.LogWarning("AdminRecipient non configuré. Email non envoyé.");
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, $"Erreur d'envoi d'email pour l'incident {incident.Id}.");
                    }
                    return RedirectToAction(nameof(Index)); 
                }
                catch (DbUpdateException ex)
                {
                    _logger.LogError(ex, "Erreur lors de la création d'un incident.");
                    var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                    ModelState.AddModelError(string.Empty, $"Erreur de sauvegarde en base de données. Détails: {innerMessage}");
                }
            }
            
            PopulateTechniciansViewBag(incident.TechnicienAffecteId); 
            
            return View(incident);
        }

        // GET: Incidents/Details/5
        [HttpGet] 
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null || id == 0)
            {
                return NotFound();
            }

            var incident = await _context.Incidents
                .Include(i => i.Declarant)
                .Include(i => i.TechnicienAffecte)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (incident == null)
            {
                return NotFound();
            }

            return View(incident);
        }

        // ==========================================================
        // ACTION DE FERMETURE DU TICKET (CloseTicket)
        // ==========================================================
        // POST: Incidents/CloseTicket/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Technicien")] 
        public async Task<IActionResult> CloseTicket(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null) return NotFound();
            
            incident.Statut = "Fermé";
            incident.DateResolution = DateTime.Now;

            try
            {
                _context.Update(incident); 
                await _context.SaveChangesAsync();
                
                return RedirectToAction(nameof(Details), new { id = incident.Id });
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Incidents.Any(e => e.Id == id)) return NotFound();
                else throw;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la fermeture du ticket {id}.");
                return RedirectToAction(nameof(Details), new { id = incident.Id });
            }
        }
        
        // ==========================================================
        // ACTION DE RÉOUVERTURE DU TICKET (ReopenTicket)
        // ==========================================================
        // POST: Incidents/ReopenTicket/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin, Technicien")] 
        public async Task<IActionResult> ReopenTicket(int id, [FromForm] string reopenReason)
        {
            var incident = await _context.Incidents.FindAsync(id);

            if (incident == null) return NotFound();

            var currentUser = await _userManager.GetUserAsync(User);
            var currentUserName = currentUser?.Prenom + " " + currentUser?.Nom ?? "Utilisateur Inconnu";
            
            if (string.IsNullOrWhiteSpace(reopenReason))
            {
                reopenReason = "Aucune raison spécifiée.";
            }

            incident.Statut = "Ouvert";      
            incident.DateResolution = null; 
            
            try
            {
                _logger.LogInformation($"Incident n°{id} réouvert par: {currentUserName}. Motif: {reopenReason}");
                _context.Update(incident); 
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Details), new { id = incident.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Erreur lors de la réouverture de l'incident {id}.");
                return RedirectToAction(nameof(Details), new { id = incident.Id });
            }
        }
        
        // ==========================================================
        // ACTION D'ÉDITION (GET - Affichage du formulaire)
        // Restriction : Admin seulement
        // ==========================================================
        // GET: Incidents/Edit/5
        [Authorize(Roles = "Admin")] // ⬅️ Restriction des rôles (Admin seul)
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null) return NotFound();

            var incident = await _context.Incidents.FirstOrDefaultAsync(m => m.Id == id);

            if (incident == null) return NotFound();

            PopulateTechniciansViewBag(incident.TechnicienAffecteId);

            return View(incident);
        }

        // ==========================================================
        // ACTION D'ÉDITION (POST - Enregistrement)
        // Restriction : Admin seulement
        // ==========================================================
        // POST: Incidents/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Admin")] // ⬅️ Restriction des rôles (Admin seul)
        public async Task<IActionResult> Edit(int id, [Bind("Id,Titre,Description,Priorite,Statut,DateDeclaration,TechnicienAffecteId,DeclarantId")] Incident incident)
        {
            if (id != incident.Id) return NotFound();
            
            ModelState.Remove("Declarant"); 
            ModelState.Remove("TechnicienAffecte"); 

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(incident); 
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Incidents.Any(e => e.Id == incident.Id)) return NotFound();
                    else throw;
                }
                return RedirectToAction(nameof(Index));
            }
            
            PopulateTechniciansViewBag(incident.TechnicienAffecteId);
            return View(incident);
        }
        
        // ==========================================================
        // ACTION DE SUPPRESSION (GET - Confirmation)
        // Restriction : Admin seulement
        // ==========================================================
        // GET: Incidents/Delete/5
        [Authorize(Roles = "Admin")] // ⬅️ Restriction des rôles (Admin seul)
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null) return NotFound();

            var incident = await _context.Incidents.FirstOrDefaultAsync(m => m.Id == id); 

            if (incident == null) return NotFound();

            return View(incident); 
        }

        // ==========================================================
        // ACTION DE SUPPRESSION (POST - Exécution) 
        // Restriction : Admin seulement
        // ==========================================================
        // POST: Incidents/Delete/5
        [HttpPost, ActionName("Delete")] 
        [ValidateAntiForgeryToken] 
        [Authorize(Roles = "Admin")] // ⬅️ Restriction des rôles (Admin seul)
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var incident = await _context.Incidents.FindAsync(id);
            
            if (incident != null)
            {
                _context.Incidents.Remove(incident);
                await _context.SaveChangesAsync();
            }
            
            return RedirectToAction(nameof(Index)); 
        }
        

    }
}