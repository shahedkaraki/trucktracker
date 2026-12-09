using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Customers;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;


/// <summary>
/// Defines the database operations for managing customers.
/// </summary>
public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();

    /// <summary>
    /// Retrieves customers with optional search and active-status filtering,
    /// sorting, and pagination.
    /// </summary>
    Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery query);
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(int id);
    Task<bool> HasTripsAsync(int customerId);

}

