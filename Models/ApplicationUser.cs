using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

public class ApplicationUser : IdentityUser
{
    [Required]
    [PersonalData]
    public string? Nom { get; set; }

    [Required]
    [PersonalData]
    public string? Prenom { get; set; }
    // D'autres champs spécifiques peuvent être ajoutés ici
}