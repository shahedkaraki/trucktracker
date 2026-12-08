using TruckTracker.Core.DTOs.Customers;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Defines the business operations for managing customers.
/// </summary>
public interface ICustomerService
    {
    Task<List<CustomerResponseDto>> GetAllAsync();
    Task<CustomerResponseDto> GetByIdAsync(int id);
    Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto);
    Task UpdateAsync(int id, UpdateCustomerDto dto);
    Task DeleteAsync(int id);
}

