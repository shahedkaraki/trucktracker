using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

public static class TripMappingExtensions
{
    public static TripResponseDto ToDto(this Trip t) => new(
        t.Id, t.Reference, t.CustomerId,
        t.CustomerName, t.CustomerPhone, t.CustomerEmail,
        t.TruckId, t.DriverId,
        t.PlannedStart, t.ExpectedArrival,
        t.Status.ToString(),
        t.TrackingToken,
        t.Stops
            .OrderBy(s => s.Sequence)
            .Select(s => new TripStopDto(
                s.Id, s.ZoneId, s.Zone.Name, s.Zone.Type.ToString(), s.Sequence,
                s.ArrivedAt, s.ReceiverName, s.PodPhotoUrl))
            .ToList(),
        t.CancelReason);
}
