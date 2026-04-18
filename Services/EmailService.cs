using System.Net;
using System.Net.Mail;
using Microsoft.Extensions.Configuration;

namespace Kindo.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _config;

        public EmailService(IConfiguration config)
        {
            _config = config;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var host = _config["SmtpSettings:Host"] ?? "smtp.gmail.com";
            var portString = _config["SmtpSettings:Port"];
            int port = string.IsNullOrEmpty(portString) ? 587 : int.Parse(portString);
            var username = _config["SmtpSettings:Username"];
            var password = _config["SmtpSettings:Password"];
            var enableSslString = _config["SmtpSettings:EnableSsl"];
            bool enableSsl = string.IsNullOrEmpty(enableSslString) || bool.Parse(enableSslString);

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                System.Console.WriteLine($"[Email Service Mock] Link sent to {toEmail}: \n{message}");
                return;
            }

            using var client = new SmtpClient(host, port)
            {
                Credentials = new NetworkCredential(username, password),
                EnableSsl = enableSsl
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(username, "Kindo Support"),
                Subject = subject,
                Body = message,
                IsBodyHtml = true,
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}
