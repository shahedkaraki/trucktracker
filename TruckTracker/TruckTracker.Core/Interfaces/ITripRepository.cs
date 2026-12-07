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

    // ---- Writes ----

    /// <summary>Saves a new trip (with its stops) and returns it with its generated Id.</summary>
    Task<Trip> CreateAsync(Trip trip);

    /// <summary>Saves the changes made to an existing trip.</summary>
    Task UpdateAsync(Trip trip);
}
