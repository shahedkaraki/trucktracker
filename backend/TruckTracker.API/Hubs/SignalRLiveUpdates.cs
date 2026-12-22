using Microsoft.AspNetCore.SignalR;
using TruckTracker.Core.DTOs.Live;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Hubs;

public class SignalRLiveUpdates(IHubContext<TrackingHub> hub) : ILiveUpdates
{
    public Task PingAsync(LivePingDto ping) =>
        hub.Clients.Group(TrackingHub.DispatchersGroup).SendAsync("ping", ping);

    public Task AlertAsync(LiveAlertDto alert) =>
        hub.Clients.Group(TrackingHub.DispatchersGroup).SendAsync("alert", alert);

    public Task NotificationAsync(int userId, LiveNotificationDto notification) =>
        hub.Clients.User(userId.ToString()).SendAsync("notification", notification);
}
