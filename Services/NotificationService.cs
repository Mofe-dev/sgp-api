

using Microsoft.AspNetCore.SignalR;
using sgp_api.Hubs;

public class NotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public NotificationService(IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task SendNotificationToRoleAsync(string role, string message)
    {
        await _hubContext.Clients.Group(role).SendAsync("ReceiveNotification", message);
    }

}