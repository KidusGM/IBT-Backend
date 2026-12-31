
namespace AddisEatsNew.Api.HUBs
{
    public class OrderHub : Hub
    {

        public async Task Watch(int orderId)

        {

            var groupName = $"order-{orderId}";
            await Groups.AddToGroupAsync(ContextBoundObject.ConnectionId, groupName);
        }
    }
}
