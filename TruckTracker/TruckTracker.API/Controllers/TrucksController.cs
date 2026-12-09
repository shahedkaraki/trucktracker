using Microsoft.AspNetCore.Mvc;
using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Interfaces;
using Microsoft.AspNetCore.Authorization;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;

namespace TruckTracker.API.Controllers;
/// <summary>
/// Provides API endpoints for managing trucks.
/// </summary>

[ApiController]
[Route("api/trucks")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class TrucksController(ITruckService trucks) : ControllerBase
{

    /// <summary>
    /// Retrieves Trucks with pagination, search, filtering, and sorting.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<TruckResponseDto>>> GetAll(
        [FromQuery] TruckQuery query) =>
        Ok(await trucks.GetPagedAsync(query));



    [HttpGet("{id:int}")]
    public async Task<ActionResult<TruckResponseDto>> GetById(int id) =>
        Ok(await trucks.GetByIdAsync(id));


    [HttpPost]
    public async Task<ActionResult<TruckResponseDto>> Create(CreateTruckDto dto)
    {
        var truck = await trucks.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = truck.Id },
            truck);
    }


    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateTruckDto dto)
    {
        await trucks.UpdateAsync(id, dto);
        return NoContent();
    }


    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await trucks.DeleteAsync(id);
        return NoContent();
    }
}

