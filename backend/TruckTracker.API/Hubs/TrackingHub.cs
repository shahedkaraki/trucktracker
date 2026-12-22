using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using TruckTracker.Core.Constants;

namespace TruckTracker.API.Hubs;

[Authorize]
public class TrackingHub : Hub
{
    public const string DispatchersGroup = "dispatchers";

    public override async Task OnConnectedAsync()
    {
        if (Context.User!.IsInRole(Roles.Dispatcher) || Context.User.IsInRole(Roles.Admin))
            await Groups.AddToGroupAsync(Context.ConnectionId, DispatchersGroup);

        await base.OnConnectedAsync();
    }
}
