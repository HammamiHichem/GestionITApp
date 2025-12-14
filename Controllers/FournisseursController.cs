// Fichier : Controllers/FournisseursController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using GestionITApp.Data;
using GestionITApp.Models;
using System.Linq;
using System.Threading.Tasks;

namespace GestionITApp.Controllers
{
    [Authorize] // Accès restreint aux utilisateurs connectés
    public class FournisseursController : Controller
    {
        private readonly ApplicationDbContext _context;

        // Injection de dépendances du contexte de la base de données
        public FournisseursController(ApplicationDbContext context)
        {
            _context = context;
        }

        // --- 1. INDEX (Liste des Fournisseurs) ---
        // GET: Fournisseurs
        public async Task<IActionResult> Index()
        {
            return View(await _context.Fournisseurs.OrderBy(f => f.NomSociete).ToListAsync());
        }

        // --- 2. DETAILS (Affichage d'un Fournisseur) ---
        // GET: Fournisseurs/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fournisseur = await _context.Fournisseurs.FirstOrDefaultAsync(m => m.Id == id);

            if (fournisseur == null)
            {
                return NotFound();
            }

            return View(fournisseur);
        }

        // --- 3. CREATE (Créer un nouveau Fournisseur) ---
        // GET: Fournisseurs/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Fournisseurs/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("NomSociete,ContactPrincipal,Email,Telephone,DetailsContrat,DateRenouvellement")] Fournisseur fournisseur)
        {
            if (ModelState.IsValid)
            {
                _context.Add(fournisseur);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(fournisseur);
        }

        // --- 4. EDIT (Modifier un Fournisseur) ---
        // GET: Fournisseurs/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur == null)
            {
                return NotFound();
            }
            return View(fournisseur);
        }

        // POST: Fournisseurs/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,NomSociete,ContactPrincipal,Email,Telephone,DetailsContrat,DateRenouvellement")] Fournisseur fournisseur)
        {
            if (id != fournisseur.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(fournisseur);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Fournisseurs.Any(e => e.Id == id))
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
            return View(fournisseur);
        }

        // --- 5. DELETE (Supprimer un Fournisseur) ---
        // GET: Fournisseurs/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var fournisseur = await _context.Fournisseurs
                .FirstOrDefaultAsync(m => m.Id == id);
            if (fournisseur == null)
            {
                return NotFound();
            }

            return View(fournisseur);
        }

        // POST: Fournisseurs/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var fournisseur = await _context.Fournisseurs.FindAsync(id);
            if (fournisseur != null)
            {
                _context.Fournisseurs.Remove(fournisseur);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }
    }
}