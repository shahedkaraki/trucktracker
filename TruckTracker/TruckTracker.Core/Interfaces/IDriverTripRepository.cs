using TruckTracker.Core.DTOs.DriverTrips;
using TruckTracker.Core.Entities;
using static TruckTracker.Core.DTOs.DriverTrips.MyTripDtos;

namespace TruckTracker.Core.Interfaces
{
    public interface IDriverTripRepository
    {
        Task<List<MyTripDto>> GetForDriverAsync(int driverId);
        Task<Trip?> GetWithTruckAsync(int tripId);
        Task UpdateAsync(Trip trip);
    }
}
