using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;
using static TruckTracker.Core.DTOs.Pings.PingsDtos;

namespace TruckTracker.Core.Interfaces
{
    public interface IPingRepository
    {
        Task<LocationPing> CreateAsync(LocationPing ping);
        Task<List<PingResponseDto>> GetForTripAsync(int tripId);
        Task<List<TripStop>> GetOpenStopsAsync(int tripId);
        Task SaveChangesAsync();



    }
}
