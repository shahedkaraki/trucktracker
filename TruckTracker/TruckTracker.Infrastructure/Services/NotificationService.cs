using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Notifications;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

public class NotificationService(INotificationRepository notifications) : INotificationService
{
    public Task NotifyUserAsync(int userId, string title, string message, string? link = null) =>
        notifications.CreateManyAsync([New(userId, title, message, link)]);

    public async Task NotifyDispatchersAsync(string title, string message, string? link = null)
    {
        var ids = await notifications.GetActiveUserIdsInRoleAsync(Roles.Dispatcher);
        await notifications.CreateManyAsync(ids.Select(id => New(id, title, message, link)).ToList());
    }

    public Task<PagedResult<NotificationDto>> GetMineAsync(int userId, int page, int pageSize) =>
        notifications.GetPagedForUserAsync(userId, Math.Max(page, 1), Math.Clamp(pageSize, 1, 50));

    public Task<int> GetUnreadCountAsync(int userId) => notifications.CountUnreadAsync(userId);

    public async Task MarkReadAsync(int userId, int id)
    {
        var n = await notifications.GetForUserAsync(id, userId)
            ?? throw new NotFoundException($"Notification {id} was not found.");
        n.IsRead = true;
        await notifications.UpdateAsync(n);
    }

    public Task MarkAllReadAsync(int userId) => notifications.MarkAllReadAsync(userId);

    private static Notification New(int userId, string title, string message, string? link) => new()
    {
        UserId = userId,
        Title = title,
        Message = message,
        Link = link,
        IsRead = false,
        CreatedAt = DateTime.UtcNow
    };
}
