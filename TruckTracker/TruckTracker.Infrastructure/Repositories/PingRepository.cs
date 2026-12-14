using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories
{
    public class PingRepository (AppDbContext db):IPingRepository
    {
        public async Task<LocationPing> CreateAsync(LocationPing ping)
        {
            await db.LocationPings.AddAsync(ping);
            await db.SaveChangesAsync();
            return ping;
        }
        // Ordered by RecordedAt; backed by the composite index on (TripId, RecordedAt).
        public Task<List<PingResponseDto>> GetForTripAsync(int tripId) =>
            db.LocationPings.AsNoTracking()
                .Where(p => p.TripId == tripId)
                .OrderBy(p => p.RecordedAt)
                .Select(p => new PingResponseDto(
                    p.Id, p.TripId, p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
                .ToListAsync();
       
    }
}
