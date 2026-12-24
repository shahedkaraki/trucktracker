using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface ICustomerRepository
{

    Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery query);
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(int id);
    Task<bool> HasTripsAsync(int customerId);

}

