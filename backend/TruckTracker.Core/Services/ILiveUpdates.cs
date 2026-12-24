using TruckTracker.Core.DTOs.Live;

namespace TruckTracker.Core.Services;

public interface ILiveUpdates
{
    Task PingAsync(LivePingDto ping);

    Task AlertAsync(LiveAlertDto alert);

    Task NotificationAsync(int userId, LiveNotificationDto notification);
}
