using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Dashboard;
using TruckTracker.Core.Interfaces;
using TruckTracker.API.Extensions;

namespace TruckTracker.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class DashboardController(IDashboardService dashboard) : ControllerBase
{
    [HttpGet("kpis")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<KpiDto>> GetKpis() =>
        Ok(await dashboard.GetKpisAsync());

    [HttpGet("trips-completed")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<List<DailyCountDto>>> TripsCompleted() =>
        Ok(await dashboard.GetTripsCompletedPerDayAsync());

    [HttpGet("alerts-by-type")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<List<AlertTypeCountDto>>> AlertsByType() =>
        Ok(await dashboard.GetAlertsByTypeAsync());

    [HttpGet("driver")]
    [Authorize(Roles = Roles.Driver)]
    public async Task<ActionResult<DriverDashboardDto>> Driver() =>
        Ok(await dashboard.GetDriverAsync(User.GetUserId()));
}