using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

public interface ITruckRepository
{
    Task<List<Truck>> GetAllAsync();
    Task<Truck?> GetByIdAsync(int id);
    Task<Truck> CreateAsync(Truck truck);
    Task UpdateAsync(Truck truck);
    Task<bool> DeleteAsync(int id);
    Task<bool> PlateExistsAsync(string plate, int? exceptId = null);
    Task<bool> HasTripsAsync(int truckId);
}