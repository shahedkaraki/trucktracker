using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.DTOs.Trips
{
    public record CreateTripStopRequest(int ZoneId, int Sequence);

    public record CreateTripRequest(
           int CustomerId,
           string Reference,
           DateTime PlannedStart,
           DateTime ExpectedArrival,
           List<CreateTripStopRequest> Stops,
           string? CustomerName = null,
           string? CustomerPhone = null,
           string? CustomerEmail = null);

    public record AssignTripRequest(int TruckId, int DriverId);

    public record CancelTripRequest(string Reason);
}
