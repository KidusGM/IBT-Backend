
using Microsoft.AspNetCore.SignalR;
using MicroFinance.Api.RealTime.Hubs;

namespace MicroFinance.Api.RealTime.Services
{
    public class NotificationService
    {
        private readonly IHubContext<NotificationHub> _hubContext;

        public NotificationService(
            IHubContext<NotificationHub> hubContext)
        {
            _hubContext = hubContext;
        }

        public async Task SendToUserAsync(
            int userId,
            string title,
            string message)
        {
            await _hubContext.Clients
                .User(userId.ToString())
                .SendAsync("ReceiveNotification", new
                {
                    title,
                    message,
                    sentAt = DateTime.UtcNow
                });
        }

        public async Task SendToAllAsync(
            string title,
            string message)
        {
            await _hubContext.Clients.All
                .SendAsync("ReceiveNotification", new
                {
                    title,
                    message,
                    sentAt = DateTime.UtcNow
                });
        }
    }
}
