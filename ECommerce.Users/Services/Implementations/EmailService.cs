using ECommerce.Users.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Net;
using System.Net.Mail;

namespace ECommerce.Users.Services.Implementations
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly string _smtpHost;
        private readonly int _smtpPort;
        private readonly string _smtpUser;
        private readonly string _smtpPass;
        private readonly string _fromEmail;


        // constructor
        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;

            _smtpHost = _configuration["Smtp:Host"];
            _smtpPort = int.Parse(_configuration["Smtp:Port"]);
            _smtpUser = _configuration["Smtp:User"];
            _smtpPass = _configuration["Smtp:Pass"];
            _fromEmail = _configuration["Smtp:From"];
        }

        public async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            using var client = new SmtpClient(_smtpHost, _smtpPort)
            {
                Credentials = new NetworkCredential(_smtpUser, _smtpPass),
                EnableSsl = true
            };

            var mailMessage = new MailMessage
            {
                From = new MailAddress(_fromEmail),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            mailMessage.To.Add(toEmail);

            await client.SendMailAsync(mailMessage);
        }
    }
}
