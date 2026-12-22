using TruckTracker.Core.DTOs.Live;

namespace TruckTracker.Core.Interfaces;

public interface ILiveUpdates
{
    Task PingAsync(LivePingDto ping);

    Task AlertAsync(LiveAlertDto alert);

    Task NotificationAsync(int userId, LiveNotificationDto notification);
}
