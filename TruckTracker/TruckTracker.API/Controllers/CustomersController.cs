using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.DTOs;

namespace TruckTracker.API.Controllers;
/// <summary>
/// Provides API endpoints for managing customers.
/// </summary>

[ApiController]
[Route("api/customers")]
[Authorize(Roles = Roles.Dispatcher + "," + Roles.Admin)]
public class CustomersController(ICustomerService customers) : ControllerBase
{

    /// <summary>
    /// Retrieves Customers with pagination, search, filtering, and sorting.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResult<CustomerResponseDto>>> GetAll(
        [FromQuery] CustomerQuery query) =>
        Ok(await customers.GetPagedAsync(query));


    [HttpGet("{id:int}")]
    public async Task<ActionResult<CustomerResponseDto>> GetById(int id) =>
        Ok(await customers.GetByIdAsync(id));

    [HttpPost]
    public async Task<ActionResult<CustomerResponseDto>> Create(CreateCustomerDto dto)
    {
        var customer = await customers.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = customer.Id },
            customer);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateCustomerDto dto)
    {
        await customers.UpdateAsync(id, dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await customers.DeleteAsync(id);
        return NoContent();
    }
}

