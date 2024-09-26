using Microsoft.AspNetCore.SignalR;
namespace sgp_api.Controllers

{
    public class NotificationHub: Hub
	{
        public async Task SendNotification(string userId, string message)
        {
            await Clients.User(userId).SendAsync("ReceiveNotification", message);
        }

        public async Task AddToRoleGroup(string role)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, role);
        }

        public async Task RemoveFromRoleGroup(string role)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, role);
        }

    }
}

