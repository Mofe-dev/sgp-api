using Azure;
using Azure.Communication.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.AspNetCore.Mvc;
using MimeKit;

namespace sgp_api.Services
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string email, string displayName, string password);
        Task<ActionResult> SendOrderApprovalEmailAsync(string email, string displayName, string orderNumber, byte[] pdfAttachment);
        Task SendEmailAsync(string to, string subject, string body);
    }

    public class EmailService : IEmailService
    {
        private readonly EmailClient _emailClient;
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
            var connectionString = _configuration["AzureCommunicationServices:ConnectionString"];
            _emailClient = new EmailClient(connectionString);
        }

        private async Task<string> GetHtmlBodyAsync(string subject, string body)
        {
            var templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "EmailTemplates", "GeneralTemplate.html");
            string htmlTemplate = await File.ReadAllTextAsync(templatePath);
            subject = subject?.Trim() ?? string.Empty;
            body = body?.Trim() ?? string.Empty;
            return htmlTemplate.Replace("{{subject}}", subject).Replace("{{body}}", body);
        }

        // Nuevo método para enviar el correo con el PDF adjunto
        public async Task<ActionResult> SendOrderApprovalEmailAsync(string email, string displayName, string orderNumber, byte[] pdfAttachment)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(orderNumber) || pdfAttachment == null)
                return new BadRequestResult();

            var subject = "Orden aprobada";
            var body = $"Estimado {displayName},\n\nSu orden de compra #{orderNumber} ha sido aprobada.\nAdjunto encontrará el detalle de la orden en formato PDF.";
            var htmlBody = await GetHtmlBodyAsync(subject, body);

            var sender = _configuration["Email:Sender"] ?? "DoNotReply@appforge.cloud";
            var emailContent = new EmailContent(subject)
            {
                PlainText = body,
                Html = htmlBody
            };

            var emailMessage = new EmailMessage(
                senderAddress: sender,
                content: emailContent,
                recipients: new EmailRecipients([new EmailAddress(email)])
            );
            var attachments = new EmailAttachment($"Orden-{orderNumber}.pdf", "application/pdf", new BinaryData(pdfAttachment));
            emailMessage.Attachments.Add(attachments);
            try
            {
                await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
                return new OkResult();
            }
            catch (Exception ex)
            {
                // Aquí podrías loguear el error con un logger
                return new ObjectResult($"Error enviando correo: {ex.Message}") { StatusCode = StatusCodes.Status500InternalServerError };
            }
        }

        public async Task SendWelcomeEmailAsync(string email, string displayName, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(displayName) || string.IsNullOrWhiteSpace(password))
                return;

            var message = new MimeMessage();
            var sender = _configuration["Email:Sender"] ?? "mwolfy@outlook.com";
            message.From.Add(new MailboxAddress("SGP APP", sender));
            message.To.Add(new MailboxAddress(displayName, email));
            message.Subject = "Welcome to Our Service";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = $"Hello {displayName},\n\nYour account has been created. Please use the following temporary password to log in: {password}\n\nThank you!",
                HtmlBody = $"<strong>Hello {displayName},</strong><br><br>Your account has been created. Please use the following temporary password to log in: <strong>{password}</strong><br><br>Thank you!"
            };

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            var smtpServer = _configuration["Smtp:Server"];
            var smtpPort = int.Parse(_configuration["Smtp:Port"]);
            var smtpUser = _configuration["Smtp:User"];
            var smtpPass = _configuration["Smtp:Pass"];

            try
            {
                await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
                await client.AuthenticateAsync(smtpUser, smtpPass);
                await client.SendAsync(message);
                await client.DisconnectAsync(true);
            }
            catch (Exception ex)
            {
                // Aquí podrías loguear el error con un logger
            }
        }

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            if (string.IsNullOrWhiteSpace(to)) return;
            var htmlBody = await GetHtmlBodyAsync(subject, body);
            var sender = _configuration["Email:Sender"] ?? "DoNotReply@appforge.cloud";
            var emailContent = new EmailContent(subject)
            {
                PlainText = body,
                Html = htmlBody
            };

            var emailMessage = new EmailMessage(
                senderAddress: sender,
                content: emailContent,
                recipients: new EmailRecipients([new EmailAddress(to)])
            );

            await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);
        }
    }
}