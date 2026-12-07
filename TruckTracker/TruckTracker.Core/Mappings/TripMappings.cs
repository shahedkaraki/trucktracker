using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;

namespace TruckTracker.Core.Mappings;

/// <summary>
/// Manual extension-method mapping from the Trip entity to its response DTO
/// (Lecture 6, "Our Choice: Extension-Method Mapping"): explicit, no packages,
/// and it reads like English: <c>trip.ToDto()</c>. Same pattern as TruckMappingExtensions.
/// </summary>
public static class TripMappingExtensions
{
    /// <summary>
    /// Converts a Trip into a TripResponseDto.
    /// IMPORTANT: the trip must be loaded with its Stops and each stop's Zone
    /// (see TripRepository.GetWithStopsAsync), otherwise the zone name and type are missing.
    /// </summary>
    public static TripResponseDto ToDto(this Trip t) => new(
        t.Id, t.Reference, t.CustomerId,
        t.CustomerName, t.CustomerPhone, t.CustomerEmail,
        t.TruckId, t.DriverId,
        t.PlannedStart, t.ExpectedArrival,
        t.Status.ToString(),          // enum sent as text, for example "Planned"
        t.TrackingToken,
        t.Stops
            .OrderBy(s => s.Sequence) // the route is always returned in order
            .Select(s => new TripStopDto(
                s.ZoneId, s.Zone.Name, s.Zone.Type.ToString(), s.Sequence,
                s.ArrivedAt, s.ReceiverName, s.PodPhotoUrl))
            .ToList());
}
