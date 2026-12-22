using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.API.Extensions;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Notifications;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/notifications")]
[Authorize]
public class NotificationsController(INotificationService notifications) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<NotificationDto>>> GetMine(int page = 1, int pageSize = 10) =>
        Ok(await notifications.GetMineAsync(User.GetUserId(), page, pageSize));

    [HttpGet("unread-count")]
    public async Task<ActionResult<int>> UnreadCount() =>
        Ok(await notifications.GetUnreadCountAsync(User.GetUserId()));

    [HttpPost("{id:int}/read")]
    public async Task<IActionResult> MarkRead(int id)
    {
        await notifications.MarkReadAsync(User.GetUserId(), id);
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead()
    {
        await notifications.MarkAllReadAsync(User.GetUserId());
        return NoContent();
    }
}
