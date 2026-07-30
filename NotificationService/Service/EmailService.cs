using MailKit.Security;
using MimeKit;
using MailKit.Net.Smtp;
using NotificationService.Interfaces.Services;

namespace NotificationService.Service
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(
            IConfiguration configuration,
            ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendAsync(
            string to,
            string subject,
            string body)
        {
            try
            {
                // Create the email message
                var email = new MimeMessage();

                email.From.Add(
                    MailboxAddress.Parse(
                        _configuration["EmailSettings:SenderEmail"]));

                email.To.Add(
                    MailboxAddress.Parse(to));

                email.Subject = subject;

                email.Body = new TextPart("plain")
                {
                    Text = body
                };

                using var smtp = new SmtpClient();

                _logger.LogInformation(
                    "Connecting to SMTP server.");

                // Connect to the SMTP server
                await smtp.ConnectAsync(
                    _configuration["EmailSettings:SmtpServer"],
                    int.Parse(_configuration["EmailSettings:Port"]!),
                    SecureSocketOptions.StartTls);

                // Authenticate with SMTP server
                await smtp.AuthenticateAsync(
                    _configuration["EmailSettings:Username"],
                    _configuration["EmailSettings:Password"]);

                _logger.LogInformation(
                    "Sending email to {Email}.",
                    to);

                // Send the email
                await smtp.SendAsync(email);

                // Disconnect from SMTP server
                await smtp.DisconnectAsync(true);

                _logger.LogInformation(
                    "Email sent successfully to {Email}.",
                    to);

            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to send email to {Email}.",
                    to);

                throw;
            }
        }
    }
}
