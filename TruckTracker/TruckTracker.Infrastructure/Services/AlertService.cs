using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

public class AlertService(IAlertRepository alerts, IGeoService geo) : IAlertService
{
    public const double SpeedLimitKmh = 90;
    private static readonly TimeSpan DuplicateWindow = TimeSpan.FromMinutes(5);

    public async Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt)
    {
        if (speedKmh > SpeedLimitKmh) 
            await RaiseAsync(tripId, AlertType.Speeding,
                $"Speed {speedKmh:0} km/h is above the {SpeedLimitKmh:0} km/h limit.",
                latitude, longitude, recordedAt);

        var zones = await alerts.GetRestrictedZonesAsync(); 
        var zone = zones.FirstOrDefault(z => geo.IsInside(latitude, longitude, z));
        if (zone is not null)
            await RaiseAsync(tripId, AlertType.RestrictedZone,
                $"The truck entered the Restricted zone '{zone.Name}'.", latitude, longitude, recordedAt);
    }

    private async Task RaiseAsync(int tripId, AlertType type, string message,
        double latitude, double longitude, DateTime at)
    {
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
