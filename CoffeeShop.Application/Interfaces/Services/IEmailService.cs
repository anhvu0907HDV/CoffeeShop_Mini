
namespace CoffeeShop.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendEmailTemplateAsync(string to, string subject, string templateName, Dictionary<string, string> placeholders);
    }
}
