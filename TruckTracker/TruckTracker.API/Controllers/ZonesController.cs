using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Zones;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.DTOs;

namespace TruckTracker.API.Controllers;

/// <summary>
/// Provides API endpoints for managing standalone zones and
/// customer-specific Delivery zones.
/// </summary>

[ApiController]

/// <remarks>
/// Uses the base API route to support both general zone endpoints
/// and customer-specific Delivery zone endpoints.
/// </remarks>
[Route("api")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class ZonesController(IZoneService zones) : ControllerBase
{

    /// <summary>
    /// Retrieves zones with pagination, search, filtering, and sorting.
    /// </summary>
    [HttpGet("zones")]
    public async Task<ActionResult<PagedResult<ZoneResponseDto>>> GetAll(
        [FromQuery] ZoneQuery query) =>
        Ok(await zones.GetPagedAsync(query));


    /// <summary>
    /// Retrieves a specific zone by its ID.
    /// </summary>
    [HttpGet("zones/{id:int}")]
    public async Task<ActionResult<ZoneResponseDto>> GetById(int id) =>
        Ok(await zones.GetByIdAsync(id));

    /// <summary>
    /// Creates a standalone Warehouse or Restricted zone.
    /// </summary>
    [HttpPost("zones")]
    public async Task<ActionResult<ZoneResponseDto>> Create(CreateZoneDto dto)
    {
        var zone = await zones.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = zone.Id },
            zone);
    }

    /// <summary>
    /// Retrieves all Delivery zones associated with a specific customer.
    /// </summary>
    [HttpGet("customers/{customerId:int}/zones")]
    public async Task<ActionResult<List<ZoneResponseDto>>> GetForCustomer(int customerId) =>
        Ok(await zones.GetForCustomerAsync(customerId));


    /// <summary>
    /// Creates a Delivery zone associated with a specific customer.
    /// </summary>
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

    /// <summary>
    /// Updates the editable properties of an existing zone.
    /// </summary>
    [HttpPut("zones/{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateZoneDto dto)
    {
        await zones.UpdateAsync(id, dto);
        return NoContent();
    }

    /// <summary>
    /// Deletes a zone if it is not associated with any trip stop.
    /// </summary>
    [HttpDelete("zones/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await zones.DeleteAsync(id);
        return NoContent();
    }
}
