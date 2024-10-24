using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;
using System.Security.Claims;
using sgp_api.Services;
using System.IdentityModel.Tokens.Jwt;
using sgp_api.DTO;

namespace sgp_api.Hubs;
public class NotificationHub : Hub
{
    // Mapa para almacenar la relación entre connectionId y roles de usuario
    private static readonly ConcurrentDictionary<string, string> UserRoles = new();

    private readonly IGraphService _graphService;

    public NotificationHub(IGraphService graphService)
    {
        _graphService = graphService;
    }

    public override async Task OnConnectedAsync()
    {
        var httpContext = Context.GetHttpContext();
        var accessToken = httpContext.Request.Query["access_token"].ToString();

        if (!string.IsNullOrEmpty(accessToken))
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadToken(accessToken) as JwtSecurityToken;

            var userId = jwtToken?.Claims.FirstOrDefault(c => c.Type == "oid")?.Value;

            if (!string.IsNullOrEmpty(userId))
            {
                // Obtener roles desde el GraphService
                var roles = await _graphService.GetUserRolesAsync(userId);

                // Asigna el usuario a los grupos de roles
                foreach (var role in roles)
                {
                    await Groups.AddToGroupAsync(Context.ConnectionId, role);
                }

                UserRoles.TryAdd(Context.ConnectionId, userId); // Almacenar userId para desconexión
            }
        }

        await base.OnConnectedAsync();
    }


    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Eliminar el usuario desconectado de la lista
        UserRoles.TryRemove(Context.ConnectionId, out _);

        await base.OnDisconnectedAsync(exception);
    }

    // Método para enviar una notificación a usuarios con un rol específico
    public async Task SendNotificationToRole(string role, string message)
    {
        await Clients.Group(role).SendAsync("ReceiveNotification", message);
    }

    // Método para enviar actualizaciones de órdenes al dashboard
    public async Task SendOrderUpdate(PurchaseOrderDto order)
    {
        await Clients.All.SendAsync("ReceiveOrderUpdate", order);
    }


}
