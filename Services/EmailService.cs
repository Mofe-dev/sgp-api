using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace sgp_api.Services
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string email, string displayName, string password);
        Task SendOrderApprovalEmailAsync(string email, string displayName, string orderNumber, byte[] pdfAttachment);

    }

    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;

        public EmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        // Nuevo método para enviar el correo con el PDF adjunto
        public async Task SendOrderApprovalEmailAsync(string email, string displayName, string orderNumber, byte[] pdfAttachment)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SGP APP", "felrichdev@gmail.com"));
            message.To.Add(new MailboxAddress(displayName, email));
            message.Subject = $"Aprobación de Orden #{orderNumber}";

            var bodyBuilder = new BodyBuilder
            {
                TextBody = $"Estimado {displayName},\n\nSu orden de compra #{orderNumber} ha sido aprobada.\nAdjunto encontrará el detalle de la orden en formato PDF.",
                HtmlBody = $"<strong>Estimado {displayName},</strong><br><br>Su orden de compra <strong>#{orderNumber}</strong> ha sido aprobada.<br>Adjunto encontrará el detalle de la orden en formato PDF."
            };

            // Agregar el archivo PDF como adjunto
            bodyBuilder.Attachments.Add($"Orden-{orderNumber}.pdf", pdfAttachment, new ContentType("application", "pdf"));

            message.Body = bodyBuilder.ToMessageBody();

            using var client = new SmtpClient();
            var smtpServer = _configuration["Smtp:Server"];
            var smtpPort = int.Parse(_configuration["Smtp:Port"]);
            var smtpUser = _configuration["Smtp:User"];
            var smtpPass = _configuration["Smtp:Pass"];

            await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(smtpUser, smtpPass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        public async Task SendWelcomeEmailAsync(string email, string displayName, string password)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SGP APP", "mwolfy@outlook.com"));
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

            await client.ConnectAsync(smtpServer, smtpPort, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync(smtpUser, smtpPass);
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
    }
}