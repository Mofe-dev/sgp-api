using Azure;
using Azure.Communication.Email;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace sgp_api.Services
{
    public interface IEmailService
    {
        Task SendWelcomeEmailAsync(string email, string displayName, string password);
        Task SendOrderApprovalEmailAsync(string email, string displayName, string orderNumber, byte[] pdfAttachment);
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

        public async Task SendEmailAsync(string to, string subject, string body)
        {
            var htmlBody = $@"
    <div style='font-family: Arial, sans-serif; max-width:600px; margin:auto; border:1px solid #eee; border-radius:8px; overflow:hidden;'>
        <div style='background:#2d3e50; padding:20px; text-align:center;'>
            <img src='https://tudominio.com/logo.png' alt='Logo' style='height:60px; margin-bottom:10px;'/>
            <h2 style='color:#fff; margin:0;'>{subject}</h2>
        </div>
        <div style='padding:24px; background:#fff;'>
            <p style='font-size:16px;'>{body}</p>
        </div>
        <div style='background:#f5f5f5; padding:16px; text-align:center; font-size:13px; color:#888;'>
            <p>SGP APP | <a href='https://tudominio.com' style='color:#2d3e50;'>Visitar sitio</a></p>
            <p>
                <a href='https://facebook.com/tupagina'>Facebook</a> |
                <a href='https://wa.me/123456789'>WhatsApp</a>
            </p>
        </div>
    </div>
    ";

            var emailContent = new EmailContent(subject)
            {
                PlainText = body,
                Html = htmlBody
            };

            var emailMessage = new EmailMessage(
                senderAddress: "DoNotReply@appforge.cloud",
                content: emailContent,
                recipients: new EmailRecipients(new[] { new EmailAddress(to) })
            );

            await _emailClient.SendAsync(WaitUntil.Completed, emailMessage);

        }
    }
}