using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface ITruckRepository
{
    Task<List<Truck>> GetAllAsync();

    /// <summary>
    /// Retrieves a filtered, sorted, and paginated list of trucks.
    /// </summary>
    Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery query);
    Task<Truck?> GetByIdAsync(int id);
    Task<Truck> CreateAsync(Truck truck);
    Task UpdateAsync(Truck truck);
    Task<bool> DeleteAsync(int id);
    Task<bool> PlateExistsAsync(string plate, int? exceptId = null);
    Task<bool> HasTripsAsync(int truckId);

}
