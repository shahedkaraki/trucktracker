using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Audit;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/audit-logs")]
[Authorize(Roles = Roles.Admin)]
public class AuditLogsController(IAuditLogService logs) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<PagedResult<AuditLogDto>>> GetAll([FromQuery] AuditLogQuery query) =>
        Ok(await logs.GetPagedAsync(query));
}