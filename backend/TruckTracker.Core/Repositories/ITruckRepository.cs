using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trucks;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface ITruckRepository
{
    Task<PagedResult<TruckResponseDto>> GetPagedAsync(TruckQuery query);
    Task<Truck?> GetByIdAsync(int id);
    Task<Truck> CreateAsync(Truck truck);
    Task UpdateAsync(Truck truck);
    Task<bool> DeleteAsync(int id);
    Task<bool> PlateExistsAsync(string plate, int? exceptId = null);
    Task<bool> HasTripsAsync(int truckId);

}
