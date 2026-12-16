using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Trips;

public record TripQuery(
    int Page = 1, int PageSize = 10, string? Search = null, TripStatus? Status = null,
    int? CustomerId = null, int? DriverId = null, int? TruckId = null,
    DateTime? From = null, DateTime? To = null, string SortBy = "plannedStart", bool Desc = true);
