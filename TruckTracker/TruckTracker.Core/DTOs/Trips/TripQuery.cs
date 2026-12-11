using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs.Trips;

/// <summary>
/// FR-13: everything the trip list page can ask for, bound from the QUERY STRING of
/// GET /api/trips (Lecture 7: server-side pagination, search, filters and sorting).
/// Example: GET /api/trips?page=2&amp;pageSize=5&amp;search=trk&amp;status=Planned&amp;sortBy=reference&amp;desc=false
///
/// Every parameter is optional. A parameter that is left out means "do not filter on this", so
/// GET /api/trips alone returns the first 10 trips, newest planned start first.
/// This is a record with default values, the same pattern as TruckQuery, CustomerQuery and
/// ZoneQuery in FleetQueries.cs, so the whole team writes lists the same way.
/// </summary>
/// <param name="Page">Page number, starting at 1. A value below 1 is treated as 1.</param>
/// <param name="PageSize">Rows per page. Clamped to 1..50 by the repository (brief: never above 50).</param>
/// <param name="Search">Text searched in the trip reference AND the customer name (case-insensitive, partial match).</param>
/// <param name="Status">Only trips with this status: Planned, Dispatched, InTransit, Delivered, Completed or Cancelled. A wrong name is a 400.</param>
/// <param name="CustomerId">Only trips of this customer.</param>
/// <param name="DriverId">Only trips driven by this user (a User with the Driver role).</param>
/// <param name="TruckId">Only trips that use this truck.</param>
/// <param name="From">Date range start: only trips whose planned start is on or after this moment (inclusive).</param>
/// <param name="To">Date range end: only trips whose planned start is BEFORE this moment (exclusive, so To=2026-12-06 includes the whole of 5 December).</param>
/// <param name="SortBy">"plannedStart" (default), "reference" or "customer". Any other value falls back to plannedStart.</param>
/// <param name="Desc">false = ascending (A-Z, oldest first), true = descending. The default is true: newest planned start first.</param>
public record TripQuery(
    int Page = 1, int PageSize = 10, string? Search = null, TripStatus? Status = null,
    int? CustomerId = null, int? DriverId = null, int? TruckId = null,
    DateTime? From = null, DateTime? To = null, string SortBy = "plannedStart", bool Desc = true);
