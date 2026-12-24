using TruckTracker.Core.Entities;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Customers;

namespace TruckTracker.Infrastructure.Repositories;

public class CustomerRepository(AppDbContext db) : ICustomerRepository
{

    public async Task<PagedResult<CustomerResponseDto>> GetPagedAsync(CustomerQuery q)
    {
        var query = db.Customers.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var search = q.Search.Trim().ToUpper();

            query = query.Where(c =>
                c.Name.ToUpper().Contains(search) ||
                c.Email.ToUpper().Contains(search));
        }

        if (q.IsActive is not null)
            query = query.Where(c => c.IsActive == q.IsActive);

        query = q.Desc
            ? query.OrderByDescending(c => c.Name).ThenBy(c => c.Id)
            : query.OrderBy(c => c.Name).ThenBy(c => c.Id);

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

    public async Task<Customer?> GetByIdAsync(int id) =>
        await db.Customers.FindAsync(id);

    public async Task<Customer> CreateAsync(Customer customer)
    {
        db.Customers.Add(customer);
        await db.SaveChangesAsync();

        return customer;
    }

    public async Task UpdateAsync(Customer customer)
    {
        db.Customers.Update(customer);
        await db.SaveChangesAsync();
    }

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

    public Task<bool> HasTripsAsync(int customerId) =>
        db.Trips.AnyAsync(t => t.CustomerId == customerId);
}

