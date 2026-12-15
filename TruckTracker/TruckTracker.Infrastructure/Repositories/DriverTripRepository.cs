using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs.DriverTrips;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories
{
    public class DriverTripRepository(AppDbContext db) : IDriverTripRepository
    {
        public Task<List<MyTripDto>> GetForDriverAsync(int driverId) =>
         db.Trips.AsNoTracking()
           .Where(t => t.DriverId == driverId)
           .OrderByDescending(t => t.PlannedStart)
           .Select(t => new MyTripDto(
               t.Id, t.Reference, t.CustomerName, t.CustomerPhone, t.Status,
               t.PlannedStart, t.ExpectedArrival,
               t.Truck != null ? t.Truck.PlateNumber : null,
               t.Stops.OrderBy(s => s.Sequence)
                      .Select(s => new MyTripStopDto(
                          s.Sequence, s.Zone.Name, s.Zone.Type, s.Zone.Latitude, s.Zone.Longitude,
                          s.ArrivedAt, s.PodPhotoUrl != null))
               .ToList()))
               .ToListAsync();

        public Task<Trip?> GetWithTruckAsync(int tripId) =>
            db.Trips.Include(t => t.Truck)
                .FirstOrDefaultAsync(t => t.Id == tripId);

        public async Task UpdateAsync(Trip trip)
        { 
         db.Trips.Update(trip);
           await db.SaveChangesAsync();
        }

        //method that check for the proof of delivary
        public Task<Trip?> GetWithStopsAsync(int tripId) =>
    db.Trips.Include(t => t.Stops).ThenInclude(s => s.Zone)
      .FirstOrDefaultAsync(t => t.Id == tripId);



    }
}
