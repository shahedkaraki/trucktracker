using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;
using static TruckTracker.Core.DTOs.Pings.PingsDtos;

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
        public Task<List<PingResponseDto>> GetForTripAsync(int tripId) =>
            db.LocationPings
                .Where(p => p.TripId == tripId)
                .OrderBy(p => p.RecordedAt)
                .Select(p => new PingResponseDto(
                    p.Id, p.TripId, p.Latitude, p.Longitude, p.SpeedKmh, p.RecordedAt))
                .ToListAsync();
        public Task<List<TripStop>> GetOpenStopsAsync(int tripId) =>
    db.TripStops.Include(s => s.Zone)
      .Where(s => s.TripId == tripId && s.ArrivedAt == null)
      .ToListAsync();

        public async Task SaveChangesAsync() =>
            await db.SaveChangesAsync();
    }
}
