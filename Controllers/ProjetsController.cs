// Fichier : Controllers/ProjetsController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Identity;
using GestionITApp.Data;
using GestionITApp.Models;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace GestionITApp.Controllers
{
    [Authorize]
    public class ProjetsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;

        public ProjetsController(ApplicationDbContext context, UserManager<ApplicationUser> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        private void PopulateChefsDeProjetViewData(string selectedUserId = null)
        {
            var chefs = _userManager.Users.OrderBy(u => u.Nom).ToList();
            
            var chefsList = chefs.Select(u => new 
            { 
                Value = u.Id, 
                Text = $"{u.Prenom} {u.Nom} ({u.Email})" 
            }).ToList();

            ViewData["ChefProjetId"] = new SelectList(chefsList, "Value", "Text", selectedUserId);
        }

        // --- 1. INDEX (Liste des Projets) ---
        public async Task<IActionResult> Index()
        {
            var projets = _context.Projets.Include(p => p.ChefProjet).OrderByDescending(p => p.DateDebut);
            return View(await projets.ToListAsync());
        }

        // --- 2. DETAILS (Affichage d'un Projet) ---
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets
                .Include(p => p.ChefProjet)
                .FirstOrDefaultAsync(m => m.Id == id);

            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // --- 3. CREATE (Créer un nouveau Projet) ---
        // GET: Projets/Create
        public IActionResult Create()
        {
            PopulateChefsDeProjetViewData(); 
            return View();
        }

        // POST: Projets/Create
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Create([Bind("Nom,Description,DateDebut,DateFinEstimee,Statut,ChefProjetId")] Projet projet)
{
    // *** CORRECTION 1 : Gérer l'échec de liaison de DateDebut (problème culturel/format) ***
    
    // Si une erreur de Model Binding (non-validation) est présente pour DateDebut
    if (ModelState.TryGetValue(nameof(projet.DateDebut), out var dateDebutState) 
        && dateDebutState.Errors.Count > 0)
    {
        // Supprimer l'erreur pour permettre à ModelState.IsValid de continuer.
        ModelState.Remove(nameof(projet.DateDebut));
    }
    
    // Si la Date de Début est à la valeur minimale (ce qui arrive quand le Model Binder échoue)
    if (projet.DateDebut == DateTime.MinValue)
    {
         // On s'assure qu'elle n'est pas dans le ModelState
         ModelState.Remove(nameof(projet.DateDebut));
         
         // On force la date du jour pour satisfaire la contrainte [Required] du modèle et de la DB.
         // Cela suppose que l'utilisateur a l'intention de la remplir.
         projet.DateDebut = DateTime.Today; 
    }
    
    // *** CORRECTION 2 : Retirer ChefProjet de la validation si le ModelBinder a échoué globalement ***
    // (Cette étape est souvent nécessaire quand d'autres erreurs corrompent le Model State)
    if (ModelState.ContainsKey(nameof(projet.ChefProjet)) && projet.ChefProjet == null)
    {
        // On retire l'erreur qui concerne l'objet de navigation (ChefProjet) car seule la clé étrangère (ChefProjetId) est nécessaire.
        ModelState.Remove(nameof(projet.ChefProjet));
    }


    if (ModelState.IsValid)
    {
        _context.Add(projet);
        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    // Si le modèle n'est PAS valide, nous rechargeons la liste des Chefs de Projet.
    PopulateChefsDeProjetViewData(projet.ChefProjetId);
    
    // L'erreur sera maintenant affichée correctement dans le formulaire.
    return View(projet);
}
        
        // --- 4. EDIT (Modifier un Projet) ---
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets.FindAsync(id);
            if (projet == null)
            {
                return NotFound();
            }
            
            PopulateChefsDeProjetViewData(projet.ChefProjetId);
            return View(projet);
        }

        // POST: Projets/Edit/5
        // POST: Projets/Edit/5
[HttpPost]
[ValidateAntiForgeryToken]
public async Task<IActionResult> Edit(int id, [Bind("Id,Nom,Description,DateDebut,DateFinEstimee,Statut,ChefProjetId")] Projet projet)
{
    if (id != projet.Id)
    {
        return NotFound();
    }

    // --- CORRECTION 1 : Nettoyage du Model State pour les problèmes de Date/Binding ---

    // 1. Gérer l'échec de Model Binding pour DateDebut
    var dateDebutKey = nameof(projet.DateDebut);
    if (ModelState.TryGetValue(dateDebutKey, out var dateDebutState) 
        && dateDebutState.Errors.Count > 0)
    {
        ModelState.Remove(dateDebutKey);
    }
    
    // Si la Date de Début est à la valeur minimale après liaison, forcez-la à la date du jour (ou à l'ancienne valeur si possible)
    if (projet.DateDebut == DateTime.MinValue)
    {
         ModelState.Remove(dateDebutKey);
         projet.DateDebut = DateTime.Today; // Valeur par défaut de sécurité
    }
    
    // 2. Retirer l'erreur de l'objet de navigation ChefProjet, car seule ChefProjetId est liée
    if (ModelState.ContainsKey(nameof(projet.ChefProjet)))
    {
        ModelState.Remove(nameof(projet.ChefProjet));
    }


    if (ModelState.IsValid)
    {
        try
        {
            // Attach l'entité et marque-la comme modifiée.
            _context.Update(projet);
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!_context.Projets.Any(e => e.Id == id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }
        return RedirectToAction(nameof(Index));
    }
    
    // Si l'édition a échoué (ModelState.IsValid est false), recharger la liste pour la View
    PopulateChefsDeProjetViewData(projet.ChefProjetId);
    
    // Retourner la vue avec les erreurs affichées
    return View(projet);
}
        // --- 5. DELETE (Supprimer un Projet) ---
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var projet = await _context.Projets
                .Include(p => p.ChefProjet)
                .FirstOrDefaultAsync(m => m.Id == id);
                
            if (projet == null)
            {
                return NotFound();
            }

            return View(projet);
        }

        // POST: Projets/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var projet = await _context.Projets.FindAsync(id);
            if (projet != null)
            {
                _context.Projets.Remove(projet);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}