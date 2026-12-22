using TruckTracker.Core.DTOs.DriverTrips;

namespace TruckTracker.Core.Interfaces
{
    public interface IDriverTripService
    {
        Task<List<MyTripDto>> GetMyTripsAsync(int driverId);
        Task StartTripAsync(int tripId, int driverId);
        Task<ProofResultDto> RecordProofAsync(int tripId, int stopId, int driverId,
           string receiverName, Stream photo, string fileName, long length);
    }
}
