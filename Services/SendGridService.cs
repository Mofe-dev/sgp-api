using SendGrid;
using SendGrid.Helpers.Mail;

namespace sgp_api.Services
{
    public interface ISendgridEmailService
    {
        Task SendEmailAsync(string toEmail, string subject, string message);
    }

    public class SendGridEmailService : ISendgridEmailService
    {
        private readonly IConfiguration _configuration;

        public SendGridEmailService(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public async Task SendEmailAsync(string toEmail, string subject, string message)
        {
            var apiKey = _configuration["SendGrid:ApiKey"];
            var client = new SendGridClient(apiKey);
            var from = new EmailAddress(_configuration["SendGrid:FromEmail"], _configuration["SendGrid:FromName"]);
            var to = new EmailAddress(toEmail);
            var plainTextContent = message;
            var htmlContent = $"<strong>{message}</strong>";
            var msg = MailHelper.CreateSingleEmail(from, to, subject, plainTextContent, htmlContent);

            var response = await client.SendEmailAsync(msg);

            if (response.StatusCode != System.Net.HttpStatusCode.OK && response.StatusCode != System.Net.HttpStatusCode.Accepted)

            {
                var body = await response.Body.ReadAsStringAsync();
                throw new Exception($"Error al enviar el correo: {body}");
            }
        }

    }
}
