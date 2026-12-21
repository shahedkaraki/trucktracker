using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class PingRepository(AppDbContext db) : IPingRepository
{
    public async Task<LocationPing> CreateAsync(LocationPing ping)
    {
        await db.LocationPings.AddAsync(ping);
        await db.SaveChangesAsync();
        return ping;
    }
    public Task<List<PingResponseDto>> GetForTripAsync(int tripId) =>
        db.LocationPings.AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt)
            .Select(p => new PingResponseDto(
                p.Id, p.TripId, p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
            .ToListAsync();

    public Task<List<TripStop>> GetOpenStopsAsync(int tripId) =>
        db.TripStops.Include(s => s.Zone)
          .Where(s => s.TripId == tripId && s.ArrivedAt == null)
          .ToListAsync();

    public Task SaveChangesAsync() => db.SaveChangesAsync();

    public Task<bool> TripExistsAsync(int tripId) =>
        db.Trips.AsNoTracking().AnyAsync(t => t.Id == tripId);
   
    public Task<Trip?> GetTripForReplayAsync(int tripId) =>
     db.Trips.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tripId);
    public Task<List<ReplayPointDto>> GetReplayPointsAsync(int tripId) =>
        db.LocationPings.AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt)                              
            .Select(p => new ReplayPointDto(p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
            .ToListAsync();


    public Task<Trip?> GetTripForReplayAsync(int tripId) =>
     db.Trips.AsNoTracking().FirstOrDefaultAsync(t => t.Id == tripId);
    public Task<List<ReplayPointDto>> GetReplayPointsAsync(int tripId) =>
        db.LocationPings.AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderBy(p => p.RecordedAt)                               
            .Select(p => new ReplayPointDto(p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
            .ToListAsync();

    public async Task<List<ReplayAlertDto>> GetReplayAlertsAsync(int tripId)
    {
        var rows = await db.Alerts.AsNoTracking()
            .Where(a => a.TripId == tripId)
            .OrderBy(a => a.CreatedAt)
            .Select(a => new { a.Type, a.Message, a.Latitude, a.Longitude, a.CreatedAt })
            .ToListAsync();
        return rows.Select(a => new ReplayAlertDto(a.Type.ToString(), a.Message, a.Latitude, a.Longitude,
      a.CreatedAt)).ToList();
    }
} 
