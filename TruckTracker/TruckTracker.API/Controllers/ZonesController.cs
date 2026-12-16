using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.DTOs;

namespace TruckTracker.API.Controllers;

[ApiController]

[Route("api")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class ZonesController(IZoneService zones) : ControllerBase
{

    [HttpGet("zones")]
    public async Task<ActionResult<PagedResult<ZoneResponseDto>>> GetAll(
        [FromQuery] ZoneQuery query) =>
        Ok(await zones.GetPagedAsync(query));

    [HttpGet("zones/{id:int}")]
    public async Task<ActionResult<ZoneResponseDto>> GetById(int id) =>
        Ok(await zones.GetByIdAsync(id));

    [HttpPost("zones")]
    public async Task<ActionResult<ZoneResponseDto>> Create(CreateZoneDto dto)
    {
        var zone = await zones.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = zone.Id },
            zone);
    }

    [HttpGet("customers/{customerId:int}/zones")]
    public async Task<ActionResult<List<ZoneResponseDto>>> GetForCustomer(int customerId) =>
        Ok(await zones.GetForCustomerAsync(customerId));

    [HttpPost("customers/{customerId:int}/zones")]
    public async Task<ActionResult<ZoneResponseDto>> CreateForCustomer(
        int customerId,
        CreateDeliveryZoneDto dto)
    {
        var zone = await zones.CreateForCustomerAsync(customerId, dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = zone.Id },
            zone);
    }

    [HttpPut("zones/{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateZoneDto dto)
    {
        await zones.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("zones/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await zones.DeleteAsync(id);
        return NoContent();
    }
}
