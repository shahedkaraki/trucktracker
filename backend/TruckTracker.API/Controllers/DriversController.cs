using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Users;
using TruckTracker.Core.Repositories;

namespace TruckTracker.API.Controllers;

[ApiController]
[Route("api/drivers")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class DriversController(IUserRepository users) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<DriverOptionDto>>> Get() => Ok(await users.GetActiveDriversAsync());
}