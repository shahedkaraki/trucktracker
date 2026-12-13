using TruckTracker.Core.DTOs.DriverTrips;

namespace TruckTracker.Core.Interfaces
{
    public interface IDriverTripService
    {
        Task<List<MyTripDto>> GetMyTripsAsync(int driverId);
        Task StartTripAsync(int tripId, int driverId);
    }
}
