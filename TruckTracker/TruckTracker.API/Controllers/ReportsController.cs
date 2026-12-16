using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

/// <summary>
/// Exposes endpoints for downloading operational trip reports.
/// </summary>
[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class ReportsController(ITripReportService reports) : ControllerBase
{
    /// <summary>
    /// Exports a trip report for the specified UTC date range in Excel or PDF format.
    /// Pass 'from' and 'to' as UTC timestamps (e.g., 2026-12-10T00:00:00Z).
    /// </summary>
    [HttpGet("trips")]
    public async Task<IActionResult> Trips(DateTime? from, DateTime? to, string format = "excel")
    {
        var (content, contentType, fileName) = await reports.BuildAsync(from, to, format);
        return File(content, contentType, fileName);
    }
}