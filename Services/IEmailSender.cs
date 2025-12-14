using System.Threading.Tasks;

namespace GestionITApp.Services
{
    public interface IEmailSender
    {
        // Définition de la signature de la méthode
        Task SendEmailAsync(string email, string subject, string message);
    }
}