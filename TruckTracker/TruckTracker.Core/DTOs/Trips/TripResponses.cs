using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.DTOs.Trips
{
    public record TripStopDto(
        int StopId, int ZoneId, string ZoneName, string ZoneType, int Sequence,
        DateTime? ArrivedAt, string? ReceiverName, string? PodPhotoUrl);

    public record TripListItemDto(
           int Id, string Reference, string CustomerName,
           string? TruckPlate, string? DriverName,
           DateTime PlannedStart, DateTime ExpectedArrival, string Status);

    public record TripResponseDto(
        int Id, string Reference, int CustomerId,
        string CustomerName, string CustomerPhone, string CustomerEmail,
        int? TruckId, int? DriverId,
        DateTime PlannedStart, DateTime ExpectedArrival,
        string Status, string TrackingToken,
        List<TripStopDto> Stops, string? CancelReason = null);

    public record TripAlertDto(int Id, string Type, string Status, string Message, DateTime CreatedAt);

    public record RoutePointDto(double Latitude, double Longitude, double SpeedKmh, DateTime RecordedAt);

    public record TripDetailsDto(
        TripResponseDto Trip, string? TruckPlate, string? DriverName,
        DateTime? StartedAt, DateTime? DeliveredAt,
        List<TripAlertDto> Alerts, List<RoutePointDto> Route);
}
