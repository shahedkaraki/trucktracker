using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;


/// <summary>
/// Defines the database operations for managing customers.
/// </summary>
public interface ICustomerRepository
{
    Task<List<Customer>> GetAllAsync();
    Task<Customer?> GetByIdAsync(int id);
    Task<Customer> CreateAsync(Customer customer);
    Task UpdateAsync(Customer customer);
    Task<bool> DeleteAsync(int id);
    Task<bool> HasTripsAsync(int customerId);
}

