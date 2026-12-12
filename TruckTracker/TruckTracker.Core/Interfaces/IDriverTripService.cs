using System;
using System.Collections.Generic;
using System.Text;
using static TruckTracker.Core.DTOs.DriverTrips.MyTripDtos;

namespace TruckTracker.Core.Interfaces
{
    public interface IDriverTripService
    {
        Task<List<MyTripDto>> GetMyTripsAsync(int driverId);
        Task StartTripAsync(int tripId, int driverId);
    }
}
