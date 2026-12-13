using System;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

// Evaluates incoming GPS pings against speed and restricted-zone rules (FR-21).
public class AlertService(IAlertRepository alerts, IGeoService geo) : IAlertService
{
    public const double SpeedLimitKmh = 90;
    private static readonly TimeSpan DuplicateWindow = TimeSpan.FromMinutes(5);

    public async Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt)
    {
        // Speeding rule: strictly above the configured speed limit.
        if (speedKmh > SpeedLimitKmh)
            await RaiseAsync(tripId, AlertType.Speeding,
                $"Speed {speedKmh:0} km/h is above the {SpeedLimitKmh:0} km/h limit.",
                latitude, longitude, recordedAt);

        // Restricted-zone rule: trigger if the ping falls inside any restricted zone.
        var zones = await alerts.GetRestrictedZonesAsync();
        var zone = zones.FirstOrDefault(z => geo.IsInside(latitude, longitude, z));
        if (zone is not null)
            await RaiseAsync(tripId, AlertType.RestrictedZone,
                $"The truck entered the Restricted zone '{zone.Name}'.", latitude, longitude, recordedAt);
    }

    private async Task RaiseAsync(int tripId, AlertType type, string message,
        double latitude, double longitude, DateTime at)
    {
        // Suppress duplicate Open alerts of the same type for the trip within the duplicate window.
        if (await alerts.HasRecentOpenAsync(tripId, type, at - DuplicateWindow))
            return;

        await alerts.CreateAsync(new Alert
        {
            TripId = tripId,
            Type = type,
            Message = message,
            Latitude = latitude,
            Longitude = longitude,
            Status = AlertStatus.Open,
            CreatedAt = at
        });
    }
}