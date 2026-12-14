using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.API.Extensions;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

// Dispatcher and Admin alert management endpoints (FR-22).
[ApiController]
[Route("api/alerts")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class AlertsController(IAlertService alerts) : ControllerBase
{
    // GET /api/alerts -> 200 OK; 400 invalid query, 401 unauthenticated, 403 unauthorized role.
    [HttpGet]
    public async Task<ActionResult<PagedResult<AlertResponseDto>>> GetAll([FromQuery] AlertQuery query) =>
        Ok(await alerts.GetPagedAsync(query));

    // POST /api/alerts/{id}/acknowledge -> 204 No Content; 400 invalid transition, 404 not found, 401/403 auth.
    [HttpPost("{id:int}/acknowledge")]
    public async Task<IActionResult> Acknowledge(int id)
    {
        await alerts.AcknowledgeAsync(id, User.GetUserId());
        return NoContent();
    }

    // POST /api/alerts/{id}/resolve -> 204 No Content; 400 invalid note/transition, 404 not found, 401/403 auth.
    [HttpPost("{id:int}/resolve")]
    public async Task<IActionResult> Resolve(int id, ResolveAlertDto dto)
    {
        await alerts.ResolveAsync(id, User.GetUserId(), dto);
        return NoContent();
    }
}