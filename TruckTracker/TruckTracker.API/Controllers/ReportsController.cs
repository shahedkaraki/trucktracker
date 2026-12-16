using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class ReportsController(ITripReportService reports) : ControllerBase
{
    [HttpGet("trips")]
    public async Task<IActionResult> Trips(DateTime? from, DateTime? to, string format = "excel")
    {
        var (content, contentType, fileName) = await reports.BuildAsync(from, to, format);
        return File(content, contentType, fileName);
    }
}