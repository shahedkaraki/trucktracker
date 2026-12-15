using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Dashboard;
using TruckTracker.Core.Interfaces;
using TruckTracker.API.Extensions;

namespace TruckTracker.API.Controllers;

/// <summary>
/// Provides dashboard KPI and chart endpoints for administrators and dispatchers.
/// </summary>
[Route("api/[controller]")]
[ApiController]
public class DashboardController(IDashboardService dashboard) : ControllerBase
{
    /// <summary>
    /// Retrieves the key performance indicators for the dashboard.
    /// </summary>
    /// <returns>The dashboard KPI data.</returns>
    [HttpGet("kpis")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<KpiDto>> GetKpis() =>
        Ok(await dashboard.GetKpisAsync());

    /// <summary>
    /// Retrieves the number of trips completed per day over the last 14 days.
    /// </summary>
    /// <returns>The daily trip completion counts.</returns>
    [HttpGet("trips-completed")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<List<DailyCountDto>>> TripsCompleted() =>
        Ok(await dashboard.GetTripsCompletedPerDayAsync());

    /// <summary>
    /// Retrieves alert counts grouped by type over the last 30 days.
    /// </summary>
    /// <returns>The alert counts grouped by type.</returns>
    [HttpGet("alerts-by-type")]
    [Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
    public async Task<ActionResult<List<AlertTypeCountDto>>> AlertsByType() =>
        Ok(await dashboard.GetAlertsByTypeAsync());

    /// <summary>
    /// Retrieves dashboard statistics for the authenticated driver.
    /// </summary>
    /// <returns>The driver's dashboard statistics.</returns>
    [HttpGet("driver")]
    [Authorize(Roles = Roles.Driver)]
    public async Task<ActionResult<DriverDashboardDto>> Driver() =>
        Ok(await dashboard.GetDriverAsync(User.GetUserId()));
}