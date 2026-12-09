
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs
{
    /// <summary>
    /// Defines pagination, search, filtering, and sorting options for trucks.
    /// </summary>
    public record TruckQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        TruckStatus? Status = null,
        string SortBy = "plate",
        bool Desc = false);

    /// <summary>
    /// Defines pagination, search, filtering, and sorting options for customers.
    /// </summary>
    // Sorting is always based on Name.
    // Desc = false sorts ascending (A–Z); Desc = true sorts descending (Z–A).
    public record CustomerQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        bool? IsActive = null,
        bool Desc = false);

    /// <summary>
    /// Defines pagination, search, filtering, and sorting options for zones.
    /// </summary>
    // Sorting is always based on Name.
    // Desc = false sorts ascending (A–Z); Desc = true sorts descending (Z–A).
    public record ZoneQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        ZoneType? Type = null,
        int? CustomerId = null,
        bool Desc = false);
}
