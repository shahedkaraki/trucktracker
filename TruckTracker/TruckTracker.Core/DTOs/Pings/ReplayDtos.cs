using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.DTOs.Pings;

public record ReplayPointDto(double Latitude, double Longitude, double SpeedKmh, DateTime
RecordedAt);
public record ReplayAlertDto(string Type, string Message, double Latitude, double Longitude, DateTime
CreatedAt);
// Brief 10.1: everything the Play button and the time slider need.
public record TripReplayDto(
    int TripId, string Reference, DateTime? StartedAt, DateTime? DeliveredAt,
    List<ReplayPointDto> Points, List<ReplayAlertDto> Alerts);

