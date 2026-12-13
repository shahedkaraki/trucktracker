using System;

namespace TruckTracker.Core.Interfaces;

public interface IAlertService
{
    // Called by Aya's ping endpoint for every saved ping (FR-21).
    // Assumes the trip already exists and recordedAt is in UTC.
    Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt);
}