using System;
using Microsoft.AspNetCore.Mvc;
using sgp_api.DTO;
using sgp_api.Models;
using sgp_api.Services;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestsController(PdfService pdfService, BlobService blobService, PurchaseService purchaseService, IEmailService emailService, ILogger<TestsController> logger, ISendgridEmailService sendgridService) : ControllerBase
    {
        private readonly PdfService _pdfService = pdfService;
        private readonly IEmailService _emailService = emailService;
        private readonly ISendgridEmailService _sendgridService = sendgridService;
        private readonly ILogger<TestsController> _logger = logger;
        private readonly PurchaseService _purchaseService = purchaseService;
        private readonly BlobService _blobService = blobService;

        // Endpoint para probar la generación de PDF
        [HttpGet("generate-pdf")]
        public async Task<ActionResult> GeneratePdfTest()
        {
            var orderDetails = await _purchaseService.GetPurchaseOrderDetailsAsync("VV-10-00004");

            // Obtener el logo como un arreglo de bytes desde Azure Blob Storage
            byte[] logoBytes = await _blobService.GetBlobAsync("company", "vv_logo.png");

            // Generar el PDF usando el servicio
            var pdfData = _pdfService.GeneratePurchaseOrderPdf(orderDetails, logoBytes);

            // Retornar el PDF como un archivo descargable
            return File(pdfData, "application/pdf", "orden_de_compra.pdf");
        }

        // Endpoint para probar envio de correo por ECS
        [HttpPost("send-email-ecs")]
        public async Task<ActionResult> SendEmailEcs([FromBody] EmailTestRequest request)
        {
            try
            {
                await _emailService.SendEmailAsync(request.Email, "Orden aprobada", "Tu orden ha sido aprobada.");

                _logger.LogInformation("Order approved and email sent successfully.");

                return Ok(new { message = "Se ha enviado el correcto de forma exitosa" });
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }
        }

        // Endpoint para probar el envio de correo SMPT
        [HttpPost("send-email-smpt")]
        public async Task<ActionResult> SendEmailTest([FromBody] EmailTestRequest request)
        {

            try
            {
                // Validar que el campo email no esté vacío
                if (string.IsNullOrEmpty(request.Email))
                {
                    return BadRequest(new { message = "El campo 'email' es requerido." });
                }

                // Generar el PDF usando el servicio
                await _emailService.SendWelcomeEmailAsync(request.Email, "Hola mundo", "123456");

                _logger.LogInformation("Order approved and email sent successfully.");

                return Ok(new { message = "Se ha enviado el correcto de forma exitosa" });
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }

        }

        // Endpoint para probar el envio de correo por sendgrid
        [HttpPost("send-email-sengrid")]
        public async Task<ActionResult> SendEmailSengrid([FromBody] EmailTestRequest request)
        {

            try
            {
                await _sendgridService.SendEmailAsync(request.Email, "Orden aprobada", "Tu orden ha sido aprobada.");


                _logger.LogInformation("Order approved and email sent successfully.");

                return Ok(new { message = "Se ha enviado el correcto de forma exitosa" });
            }
            catch (Exception ex)
            {
                return StatusCode(400, ex.Message);
            }

        }
    }
}

