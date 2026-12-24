using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Repositories;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class TrackingRepository(AppDbContext db) : ITrackingRepository
{
    public Task<Trip?> GetByTokenAsync(string token) =>
        db.Trips.AsNoTracking()
            .Include(t => t.Stops)
            .ThenInclude(s => s.Zone)
            .FirstOrDefaultAsync(t => t.TrackingToken == token);

    public Task<PublicPositionDto?> GetLastPositionAsync(int tripId) =>
        db.LocationPings.AsNoTracking()
            .Where(p => p.TripId == tripId)
            .OrderByDescending(p => p.RecordedAt)
            .Select(p => new PublicPositionDto(p.Latitude, p.Longitude, p.RecordedAt))
            .FirstOrDefaultAsync();
}