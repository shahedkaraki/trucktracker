using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Notifications;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface INotificationRepository
{
    Task CreateManyAsync(List<Notification> items);

    Task<List<int>> GetActiveUserIdsInRoleAsync(string role);

    Task<PagedResult<NotificationDto>> GetPagedForUserAsync(int userId, int page, int pageSize);

    Task<int> CountUnreadAsync(int userId);

    Task<Notification?> GetForUserAsync(int id, int userId);

    Task UpdateAsync(Notification notification);

    Task MarkAllReadAsync(int userId);
}
