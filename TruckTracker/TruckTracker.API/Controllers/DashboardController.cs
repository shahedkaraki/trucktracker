using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Dashboard;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

/// <summary>
/// Provides dashboard KPI endpoints for administrators and dispatchers.
/// </summary>

[Route("api/[controller]")]
[ApiController]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class DashboardController(IDashboardService dashboard) : ControllerBase
{
    /// <summary>
    /// Retrieves the key performance indicators for the dashboard.
    /// </summary>
    /// <returns>The dashboard KPI data.</returns>
    [HttpGet("kpis")]
    public async Task<ActionResult<KpiDto>> GetKpis() =>
        Ok(await dashboard.GetKpisAsync());
}
