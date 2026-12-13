using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.Interfaces;

public interface IAlertService
{
    // Called by Aya's ping endpoint for every saved ping (FR-21).
    Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt);
}
