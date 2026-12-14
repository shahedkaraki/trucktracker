using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;
using static TruckTracker.Core.DTOs.Pings.PingsDtos;

namespace TruckTracker.Core.Interfaces
{
    public interface IPingService
    {

        Task<PingResponseDto> RecordAsync(int tripId, int driverId, CreatePingDto dto);
        Task<List<PingResponseDto>> GetForTripAsync(int tripId);
    }
}
