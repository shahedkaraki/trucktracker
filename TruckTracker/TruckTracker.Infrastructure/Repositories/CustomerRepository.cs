using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;


namespace TruckTracker.Infrastructure.Repositories;

/// <summary>
/// Handles database operations for managing customers.
/// </summary>

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{
    /// <summary>
    /// Retrieves all customers ordered alphabetically by name.
    /// </summary>
    public Task<List<Customer>> GetAllAsync() =>
        db.Customers
            .AsNoTracking()
            .OrderBy(c => c.Name)
            .ToListAsync();

    /// <summary>
    /// Retrieves a customer by its ID.
    /// </summary>
    public async Task<Customer?> GetByIdAsync(int id) =>
        await db.Customers.FindAsync(id);

    /// <summary>
    /// Creates a new customer and saves it to the database.
    /// </summary>
    public async Task<Customer> CreateAsync(Customer customer)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        return customer;
    }

    /// <summary>
    /// Updates an existing customer's information.
    /// </summary>
    public async Task UpdateAsync(Customer customer)
    {
        db.Customers.Update(customer);
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a customer and its associated delivery zones.
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var customer = await db.Customers.FindAsync(id);

        if (customer is null)
            return false;

        db.Zones.RemoveRange(
            db.Zones.Where(z => z.CustomerId == id));

        db.Customers.Remove(customer);

        await db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Checks whether a customer has any associated trips.
    /// </summary>
    public Task<bool> HasTripsAsync(int customerId) =>
        db.Trips.AnyAsync(t => t.CustomerId == customerId);
}

