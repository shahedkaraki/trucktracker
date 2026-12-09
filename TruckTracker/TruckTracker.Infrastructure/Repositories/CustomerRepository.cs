using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.Enums;
using TruckTracker.Core.DTOs.Customers;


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
    /// Retrieves customers with optional search and active-status filtering,
    /// sorting, and pagination.
    /// </summary>
    public async Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery q)
    {
        var query = db.Customers.AsNoTracking().AsQueryable();

        // Search by customer name or email.
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var search = q.Search.Trim().ToUpper();

            query = query.Where(c =>
                c.Name.ToUpper().Contains(search) ||
                c.Email.ToUpper().Contains(search));
        }

        // Filter by active status when provided.
        if (q.IsActive is not null)
            query = query.Where(c => c.IsActive == q.IsActive);

        // Sort by customer name.
        query = q.Desc
            ? query.OrderByDescending(c => c.Name).ThenBy(c => c.Id)
            : query.OrderBy(c => c.Name).ThenBy(c => c.Id);

        // Apply pagination limits.
        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(c => new CustomerResponseDto(
                c.Id,
                c.Name,
                c.Phone,
                c.Email,
                c.IsActive))
            .ToListAsync();

        return new PagedResult<CustomerResponseDto>(items, page, size, total);
    }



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

