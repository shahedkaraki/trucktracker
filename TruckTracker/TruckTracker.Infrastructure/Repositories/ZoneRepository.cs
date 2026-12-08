
using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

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
