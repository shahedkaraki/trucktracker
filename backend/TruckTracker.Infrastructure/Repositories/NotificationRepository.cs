using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Notifications;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class NotificationRepository(AppDbContext db) : INotificationRepository
{
    public async Task CreateManyAsync(List<Notification> items)
    {
        db.Notifications.AddRange(items);
        await db.SaveChangesAsync();
    }

    public Task<List<int>> GetActiveUserIdsInRoleAsync(string role) =>
        db.Users.Where(u => u.IsActive && u.Role.Name == role).Select(u => u.Id).ToListAsync();

    public async Task<PagedResult<NotificationDto>> GetPagedForUserAsync(int userId, int page, int pageSize)
    {
        var query = db.Notifications.AsNoTracking().Where(n => n.UserId == userId);
        var total = await query.CountAsync();
        var items = await query.OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize).Take(pageSize)
            .Select(n => new NotificationDto(n.Id, n.Title, n.Message, n.Link, n.IsRead, n.CreatedAt))
            .ToListAsync();
        return new PagedResult<NotificationDto>(items, page, pageSize, total);
    }

    public Task<int> CountUnreadAsync(int userId) =>
        db.Notifications.CountAsync(n => n.UserId == userId && !n.IsRead);

    public Task<Notification?> GetForUserAsync(int id, int userId) =>
        db.Notifications.FirstOrDefaultAsync(n => n.Id == id && n.UserId == userId);

    public async Task UpdateAsync(Notification notification)
    {
        db.Notifications.Update(notification);
        await db.SaveChangesAsync();
    }

    public async Task MarkAllReadAsync(int userId)
    {
        var unread = await db.Notifications.Where(n => n.UserId == userId && !n.IsRead).ToListAsync();
        foreach (var n in unread) n.IsRead = true;
        await db.SaveChangesAsync();
    }
}
