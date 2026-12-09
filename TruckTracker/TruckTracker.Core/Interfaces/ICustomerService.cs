using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Defines the business operations for managing customers.
/// </summary>
public interface ICustomerService
    {
    Task<List<CustomerResponseDto>> GetAllAsync();

    /// <summary>
    /// Retrieves customers with pagination, search, filtering, and sorting.
    /// </summary>
    Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery query);
    Task<CustomerResponseDto> GetByIdAsync(int id);
    Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto);
    Task UpdateAsync(int id, UpdateCustomerDto dto);
    Task DeleteAsync(int id);
}

