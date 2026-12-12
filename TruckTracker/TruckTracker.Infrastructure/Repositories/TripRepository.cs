using Microsoft.EntityFrameworkCore;
using Npgsql;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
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

    // ---- Day 6 (FR-13): the trip list ----

    /// <summary>
    /// Builds ONE page of the trip list (Lecture 7). The golden rule: everything happens in the
    /// DATABASE, never in memory. The query is built step by step (each Where only adds a SQL
    /// condition, nothing runs yet) and PostgreSQL is asked only at CountAsync / ToListAsync.
    /// Order of the steps: FILTER -> SORT -> COUNT -> PAGE -> PROJECT.
    /// </summary>
    public async Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery q)
    {
        // AsNoTracking: the list is read-only, EF Core does not need to track the rows (faster).
        // AsQueryable: lets us add the Where / OrderBy steps below one by one.
        var query = db.Trips.AsNoTracking().AsQueryable();

        // 1. SEARCH: the text may be part of the reference OR of the customer name. ToLower on both
        //    sides makes it case-insensitive; Trim ignores spaces around what the user typed.
        //    EF Core translates Contains to SQL LIKE '%text%'. A blank search is ignored.
        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();
            query = query.Where(t => t.Reference.ToLower().Contains(s)
                                  || t.CustomerName.ToLower().Contains(s));
        }

        // 2. FILTERS: each one is applied only when the client sent it, and they combine with AND
        //    (status=Planned&customerId=3 means "Planned AND of customer 3").
        if (q.Status is not null) query = query.Where(t => t.Status == q.Status);
        if (q.CustomerId is not null) query = query.Where(t => t.CustomerId == q.CustomerId);
        if (q.DriverId is not null) query = query.Where(t => t.DriverId == q.DriverId);
        if (q.TruckId is not null) query = query.Where(t => t.TruckId == q.TruckId);

        // Date range on the PLANNED START. Dates are stored in UTC (brief section 4), and
        // PostgreSQL only accepts UTC values, so the client's date is converted first.
        // From is inclusive (>=), To is exclusive (<): "to=2026-12-06" includes all of 5 December.
        if (q.From is not null) query = query.Where(t => t.PlannedStart >= q.From.Value.ToUniversalTime());
        if (q.To is not null) query = query.Where(t => t.PlannedStart < q.To.Value.ToUniversalTime());

        // 3. SORTING: only the fields we list can be sorted (a switch, never a column name typed by
        //    the client, so there is no way to sort by something private or to inject SQL).
        //    An unknown SortBy falls back to the default, planned start.
        //    ThenBy(Id) is a tie-breaker: without it two trips with the same value could swap
        //    places between page 1 and page 2, so a trip would show twice or not at all.
        query = (q.SortBy.ToLower(), q.Desc) switch
        {
            ("reference", false) => query.OrderBy(t => t.Reference).ThenBy(t => t.Id),
            ("reference", true) => query.OrderByDescending(t => t.Reference).ThenBy(t => t.Id),
            ("customer", false) => query.OrderBy(t => t.CustomerName).ThenBy(t => t.Id),
            ("customer", true) => query.OrderByDescending(t => t.CustomerName).ThenBy(t => t.Id),
            (_, false) => query.OrderBy(t => t.PlannedStart).ThenBy(t => t.Id),
            _ => query.OrderByDescending(t => t.PlannedStart).ThenBy(t => t.Id)
        };

        // 4. PAGING: protect the server from silly values. Page is at least 1; pageSize is kept
        //    between 1 and 50 (brief FR-13: "pageSize never above 50").
        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        // The total is counted AFTER the filters but BEFORE Skip/Take, so the client knows how
        // many trips match in all (to draw "page 2 of 7"), not only how many are on this page.
        var total = await query.CountAsync();

        // 5. Skip the earlier pages, take one page, and SELECT only the columns the list shows
        //    (projection): no stops, no tracking token, no full entities are loaded. EF Core joins
        //    Truck and Driver by itself; "!= null" gives a null plate/name for a trip not yet assigned.
        var rows = await query.Skip((page - 1) * size).Take(size)
            .Select(t => new
            {
                t.Id, t.Reference, t.CustomerName,
                TruckPlate = t.Truck != null ? t.Truck.PlateNumber : null,
                DriverName = t.Driver != null ? t.Driver.FullName : null,
                t.PlannedStart, t.ExpectedArrival, t.Status
            })
            .ToListAsync();

        // Status.ToString() cannot be translated to SQL for an enum stored as text, so it is done
        // here in memory, on the (at most 50) rows already loaded.
        var items = rows.Select(r => new TripListItemDto(r.Id, r.Reference, r.CustomerName, r.TruckPlate,
            r.DriverName, r.PlannedStart, r.ExpectedArrival, r.Status.ToString())).ToList();

        return new PagedResult<TripListItemDto>(items, page, size, total);
    }

    // ---- Day 7 (FR-14): the three reads behind the trip page ----

    // AsNoTracking: the trip page only READS, nothing is saved back (Lecture 7).
    // Include / ThenInclude load the related rows in the same query:
    //   Stops -> each stop's Zone   (the response shows the zone name and type)
    //   Truck                       (the plate number)
    //   Driver                      (the driver's full name; a driver is a User, brief section 4)
    // Truck and Driver are optional (nullable foreign keys), so a trip with no truck or driver yet
    // is still returned, with null in those places.
    public Task<Trip?> GetDetailsAsync(int id) =>
        db.Trips.AsNoTracking()
            .Include(t => t.Stops).ThenInclude(s => s.Zone)
            .Include(t => t.Truck)
            .Include(t => t.Driver)
            .FirstOrDefaultAsync(t => t.Id == id);

    // Oldest alert first, so the page reads like a timeline. Select (projection) takes only the five
    // columns the page shows. The enums are turned into text AFTER ToListAsync, in memory, because
    // the database stores them as text but EF Core cannot call ToString() inside the SQL query.
    public async Task<List<TripAlertDto>> GetAlertsAsync(int tripId)
    {
        var rows = await db.Alerts.AsNoTracking().Where(a => a.TripId == tripId)
            .OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            .Select(a => new { a.Id, a.Type, a.Status, a.Message, a.CreatedAt })
            .ToListAsync();
        return rows.Select(a => new TripAlertDto(a.Id, a.Type.ToString(), a.Status.ToString(), a.Message, a.CreatedAt))
            .ToList();
    }

    // The route = this trip's pings in time order. OrderBy(RecordedAt) is fast because the table
    // has an index on (TripId, RecordedAt) (LocationPingConfiguration). ThenBy(Id) keeps the order
    // stable when two pings have exactly the same time. Only four columns are read per ping.
    public Task<List<RoutePointDto>> GetRouteAsync(int tripId) =>
        db.LocationPings.AsNoTracking().Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt).ThenBy(p => p.Id)
            .Select(p => new RoutePointDto(p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
            .ToListAsync();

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
