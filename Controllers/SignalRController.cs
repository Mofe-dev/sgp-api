using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using sgp_api.Hubs;

namespace sgp_api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SignalRController : ControllerBase
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public SignalRController(IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        [HttpPost("send")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationMessage message)
        {
            if (string.IsNullOrEmpty(message.UserId) || string.IsNullOrEmpty(message.Content))
            {
                return BadRequest("UserId and Content are required.");
            }

            // Enviar la notificación a todos los usuarios (Clients.All)
            await _hubContext.Clients.All.SendAsync("ReceiveNotification", message.Content);

            // Log para asegurarse de que la notificación fue enviada
            Console.WriteLine($"Notificación enviada: {message.Content}");

            return Ok("Notification sent successfully");
        }

        // Endpoint para enviar una notificación a un rol específico
        [HttpPost("sendToRole")]
        public async Task<IActionResult> SendNotificationToRole([FromBody] RoleNotificationMessage message)
        {
            if (string.IsNullOrEmpty(message.Role) || string.IsNullOrEmpty(message.Content))
            {
                return BadRequest("Role and Content are required.");
            }

            // Enviar la notificación solo a los usuarios con el rol especificado
            await _hubContext.Clients.Group(message.Role).SendAsync("ReceiveNotification", message.Content);

            // Log para asegurarse de que la notificación fue enviada
            Console.WriteLine($"Notificación enviada al rol '{message.Role}': {message.Content}");

            return Ok($"Notification sent to role {message.Role} successfully");
        }

    }

    // Clase para manejar el mensaje de notificación para roles
    public class RoleNotificationMessage
    {
        public string Role { get; set; } // El rol al que se debe enviar la notificación
        public string Content { get; set; } // El contenido del mensaje
    }

    public class NotificationMessage
    {
        public string UserId { get; set; }
        public string Content { get; set; }
    }
}