using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.DTOs;

namespace TruckTracker.Core.Services;

public interface ICustomerService
    {

    Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery query);
    Task<CustomerResponseDto> GetByIdAsync(int id);
    Task<CustomerResponseDto> CreateAsync(CreateCustomerDto dto);
    Task UpdateAsync(int id, UpdateCustomerDto dto);
    Task DeleteAsync(int id);
}

