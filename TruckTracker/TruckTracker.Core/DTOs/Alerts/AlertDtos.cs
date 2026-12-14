using System;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Alerts;

public record AlertResponseDto(
    int Id,
    int TripId,
    string TripReference,
    string Type,
    string Status,
    string Message,
    double Latitude,
    double Longitude,
    DateTime CreatedAt,
    string? HandledBy,
    DateTime? HandledAt,
    string? ResolutionNote);

public record ResolveAlertDto(string Note);

public record AlertQuery(
    int Page = 1,
    int PageSize = 10,
    AlertStatus? Status = null,
    AlertType? Type = null,
    int? TripId = null);