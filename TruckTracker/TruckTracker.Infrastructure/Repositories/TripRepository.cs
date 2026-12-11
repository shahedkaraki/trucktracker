using Microsoft.EntityFrameworkCore;
using Npgsql;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

/// <summary>
/// WHAT IS NEW (Day 3): the database access for trips. It implements ITripRepository (declared
/// in Core/Interfaces), so TripService can ask for data without knowing it comes from
/// PostgreSQL (Lecture 3: "the one-line promise", Lecture 4: EF Core Code First).
///
/// RULE FOR THE TEAM: this class only READS and SAVES. A business rule (for example "a Restricted
/// zone cannot be a stop") never goes here; it goes in TripService.
///
/// EF Core ideas used in this file (see the lecture in brackets):
///   - async methods with the Async suffix, awaited all the way up (Lecture 5)
///   - AsNoTracking() for read-only checks, Include/ThenInclude to load related rows (Lecture 7)
///   - AppDbContext arrives through the primary constructor and is "Scoped": one instance per
///     HTTP request, shared by every repository in that request (Lecture 3)
/// </summary>
public class TripRepository(AppDbContext db) : ITripRepository
{
    public Task<Trip?> GetByIdAsync(int id) =>
        db.Trips.FirstOrDefaultAsync(t => t.Id == id);

    /// <summary>
    /// Include / ThenInclude load the stops and, for every stop, its zone in the same query
    /// (Lecture 7). Without them the stop's Zone would be null and the response could not
    /// show the zone name.
    /// </summary>
    public Task<Trip?> GetWithStopsAsync(int id) =>
        db.Trips
            .Include(t => t.Stops).ThenInclude(s => s.Zone)
            .FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ReferenceExistsAsync(string reference) =>
        db.Trips.AnyAsync(t => t.Reference == reference);

    // AsNoTracking: these two reads are only used for checking, never saved back,
    // so EF Core does not need to track them (faster, Lecture 7).
    public Task<Customer?> GetCustomerAsync(int customerId) =>
        db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == customerId);

    public Task<List<Zone>> GetZonesAsync(IReadOnlyCollection<int> zoneIds) =>
        db.Zones.AsNoTracking().Where(z => zoneIds.Contains(z.Id)).ToListAsync();

    // ---- Day 4 (FR-11 / FR-12): the four reads the assign and dispatch rules need ----

    // AsNoTracking: the truck and the driver are only CHECKED here. The service saves only the
    // trip (its TruckId and DriverId), so EF Core does not need to track them (Lecture 7).
    public Task<Truck?> GetTruckAsync(int truckId) =>
        db.Trucks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == truckId);

    // Include(Role): the service must know the user's role name to answer "is this a driver?".
    public Task<User?> GetDriverAsync(int driverId) =>
        db.Users.AsNoTracking().Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == driverId);

    // "Busy" (FR-11) = on ANOTHER trip (t.Id != exceptTripId) that is Dispatched or InTransit.
    // A Planned trip does not make a truck or driver busy, and neither does a finished one
    // (Delivered, Completed, Cancelled). Any() translates to SELECT EXISTS(...): it stops at the
    // first match instead of loading rows.
    public Task<bool> IsTruckBusyAsync(int truckId, int exceptTripId) =>
        db.Trips.AnyAsync(t => t.TruckId == truckId && t.Id != exceptTripId &&
            (t.Status == TripStatus.Dispatched || t.Status == TripStatus.InTransit));

    public Task<bool> IsDriverBusyAsync(int driverId, int exceptTripId) =>
        db.Trips.AnyAsync(t => t.DriverId == driverId && t.Id != exceptTripId &&
            (t.Status == TripStatus.Dispatched || t.Status == TripStatus.InTransit));

    // ---- Day 5 (FR-12 close): the trip together with its truck ----

    // Include(t => t.Truck) loads the truck row in the same query (Lecture 7). NO AsNoTracking here
    // on purpose: CloseAsync changes truck.Status, and EF Core can only save a change on an entity
    // it is tracking. Truck is null when no truck was ever assigned (Include then returns null).
    public Task<Trip?> GetWithTruckAsync(int id) =>
        db.Trips.Include(t => t.Truck).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Trip> CreateAsync(Trip trip)
    {
        db.Trips.Add(trip);   // adding the trip also adds its Stops (they are in trip.Stops)
        try
        {
            await db.SaveChangesAsync();   // INSERT ... RETURNING "Id"
        }
        // 23505 = PostgreSQL "unique_violation". The service already checks the reference first,
        // but two dispatchers could send the same reference at the same moment. The unique
        // index then refuses the second one; we turn that into a clean 409 instead of a 500
        // (Lecture 6: the repository throws ConflictException for duplicates).
        catch (DbUpdateException ex) when (ex.InnerException is PostgresException { SqlState: "23505" })
        {
            throw new ConflictException($"A trip with reference {trip.Reference} already exists.");
        }
        return trip;
    }

    public async Task UpdateAsync(Trip trip)
    {
        db.Trips.Update(trip);
        await db.SaveChangesAsync();
    }
}
