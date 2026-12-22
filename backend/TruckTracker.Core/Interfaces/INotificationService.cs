using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Notifications;

namespace TruckTracker.Core.Interfaces;

public interface INotificationService
{
    Task NotifyUserAsync(int userId, string title, string message, string? link = null);

    Task NotifyDispatchersAsync(string title, string message, string? link = null);

    Task<PagedResult<NotificationDto>> GetMineAsync(int userId, int page, int pageSize);

    Task<int> GetUnreadCountAsync(int userId);

    Task MarkReadAsync(int userId, int id);

    Task MarkAllReadAsync(int userId);
}
