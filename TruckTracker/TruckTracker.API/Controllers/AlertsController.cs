using DocumentFormat.OpenXml.Presentation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using TruckTracker.API.Extensions;
using TruckTracker.Core;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/alerts")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class AlertsController(IAlertService alerts) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AlertResponseDto>>> GetAll([FromQuery] AlertQuery query) =>
        Ok(await alerts.GetPagedAsync(query));

    [HttpPost("{id:int}/acknowledge")]
    public async Task<IActionResult> Acknowledge(int id)
    {
        await alerts.AcknowledgeAsync(id, User.GetUserId());
        return NoContent();
    }

    [HttpPost("{id:int}/resolve")]
    public async Task<IActionResult> Resolve(int id, ResolveAlertDto dto)
    {
        await alerts.ResolveAsync(id, User.GetUserId(), dto);
        return NoContent();
    }
}