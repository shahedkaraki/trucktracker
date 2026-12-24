using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.Live;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class LiveMapRepository(AppDbContext db) : ILiveMapRepository
{
    public async Task<List<LiveTruckDto>> GetTrucksInTransitAsync()
    {
        var rows = await db.Trips.AsNoTracking()
            .Where(t => t.Status == TripStatus.InTransit)
            .Select(t => new
            {
                t.Id,
                t.Reference,
                t.TruckId,
                TruckPlate = t.Truck != null ? t.Truck.PlateNumber : null,
                t.DriverId,
                DriverName = t.Driver != null ? t.Driver.FullName : null,
                t.ExpectedArrival,
                Last = db.LocationPings
                    .Where(p => p.TripId == t.Id)
                    .OrderByDescending(p => p.RecordedAt)
                    .Select(p => new { p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt })
                    .FirstOrDefault(),
                HasOpenAlert = db.Alerts.Any(a => a.TripId == t.Id && a.Status == AlertStatus.Open)
            })
            .ToListAsync();

        return rows.Select(r => new LiveTruckDto(
            r.Id,
            r.Reference,
            r.TruckId,
            r.TruckPlate,
            r.DriverId,
            r.DriverName,
            r.Last?.Latitude,
            r.Last?.Longitude,
            r.Last?.SpeedKmh,
            r.Last?.RecordedAt,
            r.HasOpenAlert,
            r.ExpectedArrival)).ToList();
    }
}
