using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Repositories;

public interface ITripRepository
{
    Task<Trip?> GetByIdAsync(int id);

    Task<Trip?> GetWithStopsAsync(int id);

    Task<bool> ReferenceExistsAsync(string reference);

    Task<Customer?> GetCustomerAsync(int customerId);

    Task<List<Zone>> GetZonesAsync(IReadOnlyCollection<int> zoneIds);

    Task<Truck?> GetTruckAsync(int truckId);

    Task<User?> GetDriverAsync(int driverId);

    Task<bool> IsTruckBusyAsync(int truckId, int exceptTripId);

    Task<bool> IsDriverBusyAsync(int driverId, int exceptTripId);

    Task<Trip?> GetWithTruckAsync(int id);

    Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery query);

    Task<Trip?> GetDetailsAsync(int id);

    Task<List<TripAlertDto>> GetAlertsAsync(int tripId);

    Task<List<RoutePointDto>> GetRouteAsync(int tripId);

    Task<Trip> CreateAsync(Trip trip);

    Task UpdateAsync(Trip trip);
}
