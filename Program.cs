// Fichier : Program.cs
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestionITApp.Data;
using GestionITApp.Models;
using GestionITApp.Services; 

var builder = WebApplication.CreateBuilder(args);

// 1. Configuration de la connexion MySQL
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") 
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(connectionString, 
                        ServerVersion.AutoDetect(connectionString),
                        // Spécifie où se trouvent les migrations
                        mySqlOptions => mySqlOptions.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName))
);

// 2. Configuration d'Identity (Inclusion de IdentityRole)
// 💡 IMPORTANT : On ajoute .AddRoles<IdentityRole>() et on s'assure que IdentityRole est utilisé dans AddDefaultIdentity si non spécifié
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options => // ⬅️ IdentityRole ajouté ici
    {
        // Contraintes de mot de passe pour le compte Admin : Hh50404696
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequiredLength = 8;
        options.Password.RequireNonAlphanumeric = false;
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<ApplicationDbContext>()
    .AddDefaultUI() // Permet de rendre les pages d'identité Razor disponibles
    .AddDefaultTokenProviders(); // Nécessaire pour les tokens (ex: reset de mot de passe)


// Enregistrement du service d'envoi d'email
builder.Services.AddTransient<IEmailSender, EmailSender>();


// 3. Configuration MVC et Razor Pages 
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages(); 

var app = builder.Build();

// Configuration du pipeline HTTP
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();

// 4. Ajout des middlewares d'authentification et d'autorisation
app.UseAuthentication();
app.UseAuthorization();

// =========================================================================
// LOGIQUE DE CRÉATION DE L'ADMINISTRATEUR ET DE L'ASSIGNATION DU RÔLE (SEEDING)
// =========================================================================
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>(); // ⬅️ NOUVEAU : Service pour gérer les rôles
    
    // Informations de l'Admin
    const string adminRole = "Admin"; // ⬅️ Rôle à créer
    const string adminEmail = "hichemhammami76@gmail.com";
    const string adminPassword = "Hh50404696";

    // --- 1. Créer le rôle "Admin" s'il n'existe pas ---
    if (!roleManager.RoleExistsAsync(adminRole).Result)
    {
        var roleResult = roleManager.CreateAsync(new IdentityRole(adminRole)).Result;
        if (roleResult.Succeeded)
        {
            Console.WriteLine($"[INFO] Rôle '{adminRole}' créé avec succès.");
        }
    }

    // --- 2. Créer l'utilisateur Admin s'il n'existe pas ---
    var adminUser = userManager.FindByEmailAsync(adminEmail).Result;

    if (adminUser == null)
    {
        var newAdmin = new ApplicationUser
        {
            UserName = adminEmail,
            Email = adminEmail,
            EmailConfirmed = true,
            Nom = "Hammami",
            Prenom = "Hichem"
        };

        var result = userManager.CreateAsync(newAdmin, adminPassword).Result;

        if (result.Succeeded)
        {
            adminUser = userManager.FindByEmailAsync(adminEmail).Result; // Récupère l'objet utilisateur nouvellement créé
            Console.WriteLine($"[INFO] Utilisateur Admin '{adminEmail}' créé avec succès.");
        }
        else
        {
            Console.WriteLine($"[ERREUR] Erreur lors de la création de l'admin: {string.Join(", ", result.Errors.Select(e => e.Description))}");
        }
    }

    // --- 3. Attribuer le rôle "Admin" à l'utilisateur ---
    if (adminUser != null && !userManager.IsInRoleAsync(adminUser, adminRole).Result)
    {
        var roleAssignResult = userManager.AddToRoleAsync(adminUser, adminRole).Result;
        if (roleAssignResult.Succeeded)
        {
            Console.WriteLine($"[INFO] Rôle '{adminRole}' attribué à l'utilisateur '{adminEmail}' avec succès.");
        }
        else
        {
            Console.WriteLine($"[ERREUR] Erreur lors de l'attribution du rôle Admin: {string.Join(", ", roleAssignResult.Errors.Select(e => e.Description))}");
        }
    }
}
// =========================================================================

// Mapping des routes MVC et Identity
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages(); // Mappe les pages Identity

app.Run();