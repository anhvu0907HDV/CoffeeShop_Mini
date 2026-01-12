using CoffeeShop.Application.Interfaces.Services;
using CoffeeShop.Domain.Exceptions;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Options;
using MimeKit;

namespace CoffeeShop.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _mailSettings;
        private readonly IWebHostEnvironment _env;

        public EmailService(IOptions<EmailSettings> mailSettings, IWebHostEnvironment env)
        {
            _mailSettings = mailSettings.Value;
            _env = env;
        }

        public async Task SendEmailTemplateAsync(string to, string subject, string templateName, Dictionary<string, string> placeholders)
        {
            var templatePath = Path.Combine(_env.ContentRootPath, "Email", "Templates", templateName);
            if (!File.Exists(templatePath))
                throw BusinessErrors.General($"Email template not found at path: {templatePath}");

            var template = await File.ReadAllTextAsync(templatePath);
            foreach (var p in placeholders)
            {
                template = template.Replace($"{{{{{p.Key}}}}}", p.Value);
            }

            var message = new MimeMessage();
            message.From.Add(new MailboxAddress(_mailSettings.DisplayName, _mailSettings.From));
            message.To.Add(new MailboxAddress("", to));
            message.Subject = subject;

            var bodyBuilder = new BodyBuilder { HtmlBody = template };
            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            await client.ConnectAsync(_mailSettings.SmtpServer, _mailSettings.Port, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(_mailSettings.Username, _mailSettings.Password);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

    }
}
