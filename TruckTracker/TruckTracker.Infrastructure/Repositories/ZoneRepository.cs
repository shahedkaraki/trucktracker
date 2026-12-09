using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Zones;



namespace TruckTracker.Infrastructure.Repositories;

/// <summary>
/// Handles database operations for managing zones, including customer associations
/// and checking whether zones are referenced by trip stops.
/// </summary>
public class ZoneRepository(AppDbContext db) : IZoneRepository
{
    /// <summary>
    /// Retrieves all zones ordered alphabetically by name,
    /// including their associated customer information.
    /// </summary>
    public Task<List<Zone>> GetAllAsync() =>
        db.Zones
            .AsNoTracking()
            .Include(z => z.Customer)
            .OrderBy(z => z.Name)
            .ToListAsync();


    /// <summary>
    /// Retrieves zones with optional search, type and customer filtering,
    /// sorting, and pagination.
    /// </summary>
    public async Task<PagedResult<ZoneResponseDto>> GetPagedAsync(ZoneQuery q)
    {
        var query = db.Zones.AsNoTracking().AsQueryable();

        // Search by zone name.
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var search = q.Search.Trim().ToUpper();
            query = query.Where(z => z.Name.ToUpper().Contains(search));
        }

        // Filter by zone type when provided.
        if (q.Type is not null)
            query = query.Where(z => z.Type == q.Type);

        // Filter by customer when provided.
        if (q.CustomerId is not null)
            query = query.Where(z => z.CustomerId == q.CustomerId);

        // Sort by zone name.
        query = q.Desc
            ? query.OrderByDescending(z => z.Name).ThenBy(z => z.Id)
            : query.OrderBy(z => z.Name).ThenBy(z => z.Id);

        // Apply pagination limits.
        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        var total = await query.CountAsync();

        var items = await query
            .Skip((page - 1) * size)
            .Take(size)
            .Select(z => new ZoneResponseDto(
                z.Id,
                z.CustomerId,
                z.Customer != null ? z.Customer.Name : null,
                z.Name,
                z.Type,
                z.Latitude,
                z.Longitude,
                z.RadiusMeters))
            .ToListAsync();

        return new PagedResult<ZoneResponseDto>(items, page, size, total);
    }


    /// <summary>
    /// Retrieves all zones associated with a specific customer,
    /// ordered alphabetically by name.
    /// </summary>
    public Task<List<Zone>> GetForCustomerAsync(int customerId) =>
        db.Zones
            .AsNoTracking()
            .Include(z => z.Customer)
            .Where(z => z.CustomerId == customerId)
            .OrderBy(z => z.Name)
            .ToListAsync();

    /// <summary>
    /// Retrieves a zone by its ID, including its associated customer information.
    /// Returns null if no matching zone exists.
    /// </summary>
    public Task<Zone?> GetByIdAsync(int id) =>
        db.Zones
            .Include(z => z.Customer)
            .FirstOrDefaultAsync(z => z.Id == id);

    /// <summary>
    /// Checks whether a customer with the specified ID exists in the database.
    /// </summary>
    public Task<bool> CustomerExistsAsync(int customerId) =>
        db.Customers.AnyAsync(c => c.Id == customerId);

    /// <summary>
    /// Creates a new zone and saves it to the database.
    /// </summary>
    public async Task<Zone> CreateAsync(Zone zone)
    {
        db.Zones.Add(zone);
        await db.SaveChangesAsync();

        return zone;
    }

    /// <summary>
    /// Updates an existing zone and saves the changes to the database.
    /// </summary>
    public async Task UpdateAsync(Zone zone)
    {
        db.Zones.Update(zone);
        await db.SaveChangesAsync();
    }

    /// <summary>
    /// Deletes a zone by its ID.
    /// Returns false if the zone does not exist.
    /// </summary>
    public async Task<bool> DeleteAsync(int id)
    {
        var zone = await db.Zones.FindAsync(id);

        if (zone is null)
            return false;

        db.Zones.Remove(zone);
        await db.SaveChangesAsync();

        return true;
    }

    /// <summary>
    /// Checks whether a zone is referenced by any trip stop.
    /// Used to prevent deletion of zones that are part of existing trips.
    /// </summary>
    public Task<bool> IsUsedInTripsAsync(int zoneId) =>
        db.TripStops.AnyAsync(s => s.ZoneId == zoneId);
}
