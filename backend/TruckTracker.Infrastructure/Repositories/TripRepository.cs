using Microsoft.EntityFrameworkCore;
using Npgsql;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class TripRepository(AppDbContext db) : ITripRepository
{
    public Task<Trip?> GetByIdAsync(int id) =>
        db.Trips.FirstOrDefaultAsync(t => t.Id == id);

    public Task<Trip?> GetWithStopsAsync(int id) =>
        db.Trips
            .Include(t => t.Stops).ThenInclude(s => s.Zone)
            .FirstOrDefaultAsync(t => t.Id == id);

    public Task<bool> ReferenceExistsAsync(string reference) =>
        db.Trips.AnyAsync(t => t.Reference == reference);

    public Task<Customer?> GetCustomerAsync(int customerId) =>
        db.Customers.AsNoTracking().FirstOrDefaultAsync(c => c.Id == customerId);

    public Task<List<Zone>> GetZonesAsync(IReadOnlyCollection<int> zoneIds) =>
        db.Zones.AsNoTracking().Where(z => zoneIds.Contains(z.Id)).ToListAsync();

    public Task<Truck?> GetTruckAsync(int truckId) =>
        db.Trucks.AsNoTracking().FirstOrDefaultAsync(t => t.Id == truckId);

    public Task<User?> GetDriverAsync(int driverId) =>
        db.Users.AsNoTracking().Include(u => u.Role).FirstOrDefaultAsync(u => u.Id == driverId);

    public Task<bool> IsTruckBusyAsync(int truckId, int exceptTripId) =>
        db.Trips.AnyAsync(t => t.TruckId == truckId && t.Id != exceptTripId &&
            (t.Status == TripStatus.Dispatched || t.Status == TripStatus.InTransit));

    public Task<bool> IsDriverBusyAsync(int driverId, int exceptTripId) =>
        db.Trips.AnyAsync(t => t.DriverId == driverId && t.Id != exceptTripId &&
            (t.Status == TripStatus.Dispatched || t.Status == TripStatus.InTransit));

    public async Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery q)
    {
        var query = db.Trips.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(q.Search))
        {
            var s = q.Search.Trim().ToLower();
            query = query.Where(t => t.Reference.ToLower().Contains(s)
                                  || t.CustomerName.ToLower().Contains(s));
        }

        if (q.Status is not null) query = query.Where(t => t.Status == q.Status);
        if (q.CustomerId is not null) query = query.Where(t => t.CustomerId == q.CustomerId);
        if (q.DriverId is not null) query = query.Where(t => t.DriverId == q.DriverId);
        if (q.TruckId is not null) query = query.Where(t => t.TruckId == q.TruckId);

        if (q.From is not null) query = query.Where(t => t.PlannedStart >= q.From.Value.ToUniversalTime());
        if (q.To is not null) query = query.Where(t => t.PlannedStart < q.To.Value.ToUniversalTime());

        query = (q.SortBy.ToLower(), q.Desc) switch
        {
            ("reference", false) => query.OrderBy(t => t.Reference).ThenBy(t => t.Id),
            ("reference", true) => query.OrderByDescending(t => t.Reference).ThenBy(t => t.Id),
            ("customer", false) => query.OrderBy(t => t.CustomerName).ThenBy(t => t.Id),
            ("customer", true) => query.OrderByDescending(t => t.CustomerName).ThenBy(t => t.Id),
            (_, false) => query.OrderBy(t => t.PlannedStart).ThenBy(t => t.Id),
            _ => query.OrderByDescending(t => t.PlannedStart).ThenBy(t => t.Id)
        };

        var page = Math.Max(q.Page, 1);
        var size = Math.Clamp(q.PageSize, 1, 50);

        var total = await query.CountAsync();

        var rows = await query.Skip((page - 1) * size).Take(size)
            .Select(t => new
            {
                t.Id, t.Reference, t.CustomerName,
                TruckPlate = t.Truck != null ? t.Truck.PlateNumber : null,
                DriverName = t.Driver != null ? t.Driver.FullName : null,
                t.PlannedStart, t.ExpectedArrival, t.Status
            })
            .ToListAsync();

        var items = rows.Select(r => new TripListItemDto(r.Id, r.Reference, r.CustomerName, r.TruckPlate,
            r.DriverName, r.PlannedStart, r.ExpectedArrival, r.Status.ToString())).ToList();

        return new PagedResult<TripListItemDto>(items, page, size, total);
    }

    public Task<Trip?> GetDetailsAsync(int id) =>
        db.Trips.AsNoTracking()
            .Include(t => t.Stops).ThenInclude(s => s.Zone)
            .Include(t => t.Truck)
            .Include(t => t.Driver)
            .FirstOrDefaultAsync(t => t.Id == id);

    public async Task<List<TripAlertDto>> GetAlertsAsync(int tripId)
    {
        var rows = await db.Alerts.AsNoTracking().Where(a => a.TripId == tripId)
            .OrderBy(a => a.CreatedAt).ThenBy(a => a.Id)
            .Select(a => new { a.Id, a.Type, a.Status, a.Message, a.CreatedAt })
            .ToListAsync();
        return rows.Select(a => new TripAlertDto(a.Id, a.Type.ToString(), a.Status.ToString(), a.Message, a.CreatedAt))
            .ToList();
    }

    public Task<List<RoutePointDto>> GetRouteAsync(int tripId) =>
        db.LocationPings.AsNoTracking().Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt).ThenBy(p => p.Id)
            .Select(p => new RoutePointDto(p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
            .ToListAsync();

    public Task<Trip?> GetWithTruckAsync(int id) =>
        db.Trips.Include(t => t.Truck).FirstOrDefaultAsync(t => t.Id == id);

    public async Task<Trip> CreateAsync(Trip trip)
    {
        db.Trips.Add(trip);
        try
        {
            await db.SaveChangesAsync();
        }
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
