using TruckTracker.Core.DTOs.Tracking;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

public class TrackingService(ITrackingRepository tracking) : ITrackingService
{
    private const int ExpirationHoursAfterCompletion = 24;

    public async Task<PublicTrackingDto> GetAsync(string token)
    {
        // Reject unknown tokens with 404 via NotFoundException.
        var trip = await tracking.GetByTokenAsync(token)
            ?? throw new NotFoundException("This tracking link does not exist.");

        // Link stops working 24 hours after the trip transitions to Completed.
        var cutoff = DateTime.UtcNow.AddHours(-ExpirationHoursAfterCompletion);
        if (trip.Status == TripStatus.Completed && trip.CompletedAt < cutoff)
            throw new NotFoundException("This tracking link has expired.");

        // Order stops by sequence and project only public-safe fields.
        var stops = trip.Stops
            .OrderBy(s => s.Sequence)
            .Select(s => new PublicStopDto(
                s.Sequence,
                s.Zone.Name,
                s.Zone.Latitude,
                s.Zone.Longitude,
                s.ArrivedAt))
            .ToList();

        var lastPosition = await tracking.GetLastPositionAsync(trip.Id);

        return new PublicTrackingDto(
            trip.Reference,
            trip.Status.ToString(),
            trip.ExpectedArrival,
            lastPosition,
            stops);
    }
}