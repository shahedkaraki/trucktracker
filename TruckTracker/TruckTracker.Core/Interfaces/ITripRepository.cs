using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Contract for reading and saving trips (Lecture 3/5: the service talks to this
/// interface, never to the database directly; the implementation lives in
/// Infrastructure/Repositories/TripRepository.cs).
///
/// The repository only reads and writes data. The business rules (is the customer
/// active? is the zone Restricted? ...) are checked by TripService, not here.
/// </summary>
public interface ITripRepository
{
    /// <summary>Gets one trip by id WITHOUT its stops, or null if it does not exist.</summary>
    Task<Trip?> GetByIdAsync(int id);

    /// <summary>
    /// Gets one trip with its stops AND each stop's zone loaded (needed to build the
    /// response, which shows the zone name and type). Null if the trip does not exist.
    /// </summary>
    Task<Trip?> GetWithStopsAsync(int id);

    /// <summary>True if a trip with this reference already exists (references are unique).</summary>
    Task<bool> ReferenceExistsAsync(string reference);

    // ---- What FR-10 reads to check a new trip ----

    /// <summary>Gets the customer the trip is for, or null if there is no such customer.</summary>
    Task<Customer?> GetCustomerAsync(int customerId);

    /// <summary>
    /// Gets the zones with these ids. If the result has fewer zones than ids,
    /// at least one id does not exist (the service answers 400).
    /// </summary>
    Task<List<Zone>> GetZonesAsync(IReadOnlyCollection<int> zoneIds);

    // ---- What FR-11 (assign) and FR-12 (dispatch) read ----

    /// <summary>Gets a truck by id (read-only), or null if there is no such truck.</summary>
    Task<Truck?> GetTruckAsync(int truckId);

    /// <summary>
    /// Gets a user by id WITH their Role loaded (read-only), or null if there is no such user.
    /// There is no separate Driver table: a driver is a User whose Role is "Driver", so the
    /// service reads the Role to check the user really is a driver.
    /// </summary>
    Task<User?> GetDriverAsync(int driverId);

    /// <summary>
    /// "Busy" (FR-11) = the truck is on ANOTHER trip that is Dispatched or InTransit.
    /// exceptTripId is the trip we are working on, so a trip never blocks itself.
    /// </summary>
    Task<bool> IsTruckBusyAsync(int truckId, int exceptTripId);

    /// <summary>Same rule for a driver: on ANOTHER trip that is Dispatched or InTransit.</summary>
    Task<bool> IsDriverBusyAsync(int driverId, int exceptTripId);

    // ---- What FR-12 close reads ----

    /// <summary>
    /// Gets one trip WITH its truck loaded (null if the trip does not exist). Closing a trip must
    /// also set the truck back to Available, so the service needs the Truck object. The returned
    /// trip and truck are TRACKED by EF Core, so one UpdateAsync saves both changes together.
    /// </summary>
    Task<Trip?> GetWithTruckAsync(int id);

    // ---- What FR-13 (the trip list) reads ----

    /// <summary>
    /// One page of the trip list with search, filters and sorting applied IN THE DATABASE
    /// (Lecture 7). Returns small TripListItemDto rows (not entities) together with the paging
    /// numbers, so the client can draw "page 2 of 7". See TripQuery for every option.
    /// </summary>
    Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery query);

    // ---- What FR-14 (the trip page) reads: three small queries, one per part of the page ----

    /// <summary>
    /// Gets one trip for the trip page (read-only) with EVERYTHING its header needs loaded: the stops
    /// with each stop's zone, the truck and the driver. Null if the trip does not exist (the service
    /// answers 404). The trip's alerts and route are NOT loaded here: they have their own queries
    /// below, so each can be ordered and projected on its own.
    /// </summary>
    Task<Trip?> GetDetailsAsync(int id);

    /// <summary>The alerts of one trip, oldest first, already shaped as DTOs. Empty list if none.</summary>
    Task<List<TripAlertDto>> GetAlertsAsync(int tripId);

    /// <summary>
    /// The route travelled so far: the saved location pings of one trip in time order (oldest
    /// first), already shaped as DTOs. Empty list if the truck has not sent any ping yet.
    /// </summary>
    Task<List<RoutePointDto>> GetRouteAsync(int tripId);

    // ---- Writes ----

    /// <summary>Saves a new trip (with its stops) and returns it with its generated Id.</summary>
    Task<Trip> CreateAsync(Trip trip);

    /// <summary>Saves the changes made to an existing trip.</summary>
    Task UpdateAsync(Trip trip);
}
