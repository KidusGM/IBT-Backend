
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MicroFinance.Api.Configurations;
using Microsoft.Extensions.Options;
using MimeKit;

namespace MicroFinance.Api.Services
{
    public class EmailService
    {
        private readonly EmailSettings _settings;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IOptions<EmailSettings> settings,
            ILogger<EmailService> logger)
        {
            _settings = settings.Value;
            _logger = logger;
        }

        public async Task<(bool Success, string Message)> SendEmailAsync(
            string recipientEmail,
            string subject,
            string plainTextBody,
            string htmlBody)
        {
            if (string.IsNullOrWhiteSpace(recipientEmail))
                return (false, "Recipient email is required.");

            if (string.IsNullOrWhiteSpace(_settings.SenderEmail) ||
                string.IsNullOrWhiteSpace(_settings.Username) ||
                string.IsNullOrWhiteSpace(_settings.AppPassword))
            {
                _logger.LogError("Email settings are incomplete.");

                return (false, "Email service is not configured.");
            }

            var email = new MimeMessage();

            email.From.Add(new MailboxAddress(
                _settings.SenderName,
                _settings.SenderEmail));

            email.To.Add(MailboxAddress.Parse(recipientEmail));

            email.Subject = subject;

            var bodyBuilder = new BodyBuilder
            {
                TextBody = plainTextBody,
                HtmlBody = htmlBody
            };

            email.Body = bodyBuilder.ToMessageBody();

            try
            {
                using var smtp = new SmtpClient();

                var secureSocketOptions = _settings.EnableSsl
                    ? SecureSocketOptions.StartTls
                    : SecureSocketOptions.None;

                await smtp.ConnectAsync(
                    _settings.SmtpServer,
                    _settings.Port,
                    secureSocketOptions);

                await smtp.AuthenticateAsync(
                    _settings.Username,
                    _settings.AppPassword);

                await smtp.SendAsync(email);

                await smtp.DisconnectAsync(true);

                _logger.LogInformation(
                    "Email successfully sent to {Recipient}. Subject: {Subject}",
                    recipientEmail,
                    subject);

                return (true, "Email sent successfully.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send email to {Recipient}.",
                    recipientEmail);

                return (false, "Email delivery failed.");
            }
        }
    }
}
