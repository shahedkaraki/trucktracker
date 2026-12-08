using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Defines the database operations for managing zones, including retrieving,
/// creating, updating, deleting, and checking their associations with customers and trips.
/// </summary>
public interface IZoneRepository
{
    Task<List<Zone>> GetAllAsync();
    Task<List<Zone>> GetForCustomerAsync(int customerId);
    Task<Zone?> GetByIdAsync(int id);
    Task<bool> CustomerExistsAsync(int customerId);
    Task<Zone> CreateAsync(Zone zone);
    Task UpdateAsync(Zone zone);
    Task<bool> DeleteAsync(int id);
    Task<bool> IsUsedInTripsAsync(int zoneId);
}
