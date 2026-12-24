using TruckTracker.Core.DTOs.DriverTrips;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories
{
    public interface IDriverTripRepository
    {
        Task<List<MyTripDto>> GetForDriverAsync(int driverId);
        Task<Trip?> GetWithTruckAsync(int tripId);
        Task UpdateAsync(Trip trip);
        Task<Trip?> GetWithStopsAsync(int tripId);
    }
}
