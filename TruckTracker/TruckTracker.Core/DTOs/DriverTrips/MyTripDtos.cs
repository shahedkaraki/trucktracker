using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.DriverTrips
{
    public class MyTripDtos
    {
        public record MyTripStopDto(
            int Sequence,
            string ZoneName,
            ZoneType ZoneType,
            double Latitude,
            double Longitude,
            DateTime? ArrivedAt,
            bool HasProofOfDelivery
        );
        public record MyTripDto(
            int Id,
            string Reference,
            string CustomerName,
            string CustomerPhone,
            TripStatus Status,
            DateTime PlannedStart,
            DateTime ExpectedArrival,
            string? TruckPlate,
            List<MyTripStopDto> Stops
        );
    }
}
