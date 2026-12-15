using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

// Repository providing read-only trip and latest GPS ping data for public tracking links (FR-23).
public class TrackingRepository(AppDbContext db) : ITrackingRepository
{
    // Read-only query using AsNoTracking since public tracking does not mutate trip state.
    public Task<Trip?> GetByTokenAsync(string token) =>
        db.Trips.AsNoTracking()
            .Include(t => t.Stops)
            .ThenInclude(s => s.Zone)
            .FirstOrDefaultAsync(t => t.TrackingToken == token);

    // Orders by RecordedAt descending so FirstOrDefaultAsync picks the latest ping.
    public Task<PublicPositionDto?> GetLastPositionAsync(int tripId) =>
        db.LocationPings.AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderByDescending(p => p.RecordedAt)
            .Select(p => new PublicPositionDto(p.Latitude, p.Longitude, p.RecordedAt))
            .FirstOrDefaultAsync();
}