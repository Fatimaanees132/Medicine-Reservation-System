using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace MediReserve.Hubs;

[Authorize(Roles = "Customer")]
public class ReservationNotificationHub : Hub
{
    public override async Task OnConnectedAsync()
    {
        if (!string.IsNullOrWhiteSpace(Context.UserIdentifier))
            await Groups.AddToGroupAsync(Context.ConnectionId, $"customer-{Context.UserIdentifier}");
        await base.OnConnectedAsync();
    }
}
