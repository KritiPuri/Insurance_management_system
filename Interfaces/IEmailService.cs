using System.Threading.Tasks;

namespace InsuranceManagementSystem.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
    }
}
