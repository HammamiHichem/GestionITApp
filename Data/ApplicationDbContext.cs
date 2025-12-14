// Fichier : Data/ApplicationDbContext.cs (Mise à jour)

using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using GestionITApp.Models;

namespace GestionITApp.Data 
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // =======================================================
        // AJOUT DES DBSETS POUR LES MODULES MÉTIER
        // =======================================================
        public DbSet<Incident> Incidents { get; set; }
        public DbSet<Projet> Projets { get; set; }
        public DbSet<Fournisseur> Fournisseurs { get; set; }
        // =======================================================
    }
}