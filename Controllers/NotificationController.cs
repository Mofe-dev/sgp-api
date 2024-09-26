using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.NotificationHubs;
using Microsoft.Graph.Models;
using Microsoft.Graph.Models.Security;
using Org.BouncyCastle.Asn1.X509;
using sgp_api.DTO;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NotificationController: ControllerBase
	{
        private readonly NotificationService _notificationService;
        private readonly ILogger<PurchaseController> _logger;

        public NotificationController(NotificationService notificationService, ILogger<PurchaseController> logger)
		{
            _notificationService = notificationService;
        }


        [HttpPost("register")]
        public async Task<IActionResult> RegisterDevice([FromBody] DeviceRegistrationDto registration)
        {
            if (string.IsNullOrEmpty(registration.Subscription.Endpoint))
            {
                return BadRequest("Invalid device registration.");
            }

            try
            {
                // Registra el dispositivo en el Notification Hub

                var browserPushSubscription = new BrowserPushSubscription
                {
                    Endpoint = "",
                    P256DH = "",
                    Auth = "",
                };

                var browserInstallation = new BrowserInstallation
                {
                    InstallationId = installationId,
                    Tags = tags,
                    Subscription = browserPushSubscription,
                    UserId = userId,
                    ExpirationTime = DateTime.UtcNow.AddDays(1),
                };

                await notificationHubClient.CreateOrUpdateInstallationAsync(browserInstallation);

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError($"Error registering device: {ex.Message}");
                return StatusCode(500, "An error occurred while registering the device.");
            }
        }

    }
}

