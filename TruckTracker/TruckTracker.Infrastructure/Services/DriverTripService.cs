using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Repositories;
using static TruckTracker.Core.DTOs.DriverTrips.MyTripDtos;

namespace TruckTracker.Infrastructure.Services
{
    public class DriverTripService (IDriverTripRepository trips) : IDriverTripService
    {
        //search for a driver through id in the repository
        public Task<List<MyTripDto>> GetMyTripsAsync(int driverId) =>
            trips.GetForDriverAsync(driverId);

        //start a trip for a driver
        public async Task StartTripAsync(int tripId, int driverId)
        {
            var trip = await trips.GetWithTruckAsync(tripId)
                ?? throw new NotFoundException($"Trip with id {tripId} not found.");

            //check if the trip is assigned to the driver
            if(trip.DriverId != driverId)
                throw new ForbiddenException($"Trip with id {tripId} is not assigned to you.");
            //check if the trip is in planned status
            if(trip.Status != TripStatus.Dispatched)
                throw new BadRequestException($"Only a Dispatched trip can be started. This trip is {trip.Status}.");
            trip.Status = TripStatus.InTransit;
            trip.StartedAt = DateTime.UtcNow;

            //Notice that we checked all the rules and now to update the truck status to on trip.
            if (trip.Truck != null)
                trip.Truck.Status = TruckStatus.OnTrip;

            await trips.UpdateAsync(trip);

        }



    }
}
