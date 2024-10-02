using Microsoft.AspNetCore.SignalR;
using System.Collections.Concurrent;

namespace sgp_api.Hubs;
public class NotificationHub : Hub
{
    // Mapa para almacenar la relación entre connectionId y roles de usuario
    private static readonly ConcurrentDictionary<string, string> UserRoles = new();

    /*
    public override async Task OnConnectedAsync()
    {
        // Obtener el rol del usuario desde el contexto de Claims de EntraID
        var userRole = Context.User?.FindFirst(ClaimTypes.Role)?.Value;

        if (userRole != null)
        {
            // Almacenar el connectionId y el rol del usuario
            UserRoles.TryAdd(Context.ConnectionId, userRole);
        }

        await base.OnConnectedAsync();
    }
    */

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        // Eliminar el usuario desconectado de la lista
        UserRoles.TryRemove(Context.ConnectionId, out _);

        await base.OnDisconnectedAsync(exception);
    }

    // Método para enviar una notificación a usuarios con un rol específico
    public async Task SendNotificationToRole(string role, string message)
    {
        var connections = UserRoles
            .Where(x => x.Value == role)
            .Select(x => x.Key)
            .ToList();

        foreach (var connectionId in connections)
        {
            await Clients.Client(connectionId).SendAsync("ReceiveNotification", message);
        }
    }
}
