using Application.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Configuration;
using sib_api_v3_sdk.Api;
using sib_api_v3_sdk.Client;
using sib_api_v3_sdk.Model;

namespace Infrastructure.Services.Implementation
{
    public class EmailService : IEmailService
    {
        private readonly ILogger<EmailService> _logger;
        private readonly IConfiguration _configuration;

        public EmailService(ILogger<EmailService> logger, IConfiguration configuration)
        {
            _logger = logger;
            _configuration = configuration;
        }

        public async System.Threading.Tasks.Task SendPasswordResetEmailAsync(string email, string token, CancellationToken ct)
        {
            _logger.LogInformation("Sending password reset email to {Email}. Token: {Token}", email, token);

            var apiKey = _configuration["BrevoSettings:ApiKey"];
            var fromEmail = _configuration["BrevoSettings:FromEmail"];
            var fromName = _configuration["BrevoSettings:FromName"] ?? "Shamilco App";

            if (string.IsNullOrEmpty(apiKey) || string.IsNullOrEmpty(fromEmail))
            {
                _logger.LogWarning("Brevo Email settings are incomplete. Skipping email sending.");
                return;
            }

            Configuration.Default.ApiKey["api-key"] = apiKey;
            var apiInstance = new TransactionalEmailsApi();

            var sender = new SendSmtpEmailSender(fromName, fromEmail);
            var to = new List<SendSmtpEmailTo> { new SendSmtpEmailTo(email) };

            var sendSmtpEmail = new SendSmtpEmail(
                sender: sender,
                to: to,
                subject: "Password Reset Request",
                textContent: $"Please reset your password using this token: {token}"
            );

            try
            {
                await apiInstance.SendTransacEmailAsync(sendSmtpEmail);
                _logger.LogInformation("Password reset email sent successfully to {Email}", email);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email to {Email}", email);
                throw;
            }
        }
    }
}