
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.DTOs
{
    public record TruckQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        TruckStatus? Status = null,
        string SortBy = "plate",
        bool Desc = false);

    public record CustomerQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        bool? IsActive = null,
        bool Desc = false);

    public record ZoneQuery(
        int Page = 1,
        int PageSize = 10,
        string? Search = null,
        ZoneType? Type = null,
        int? CustomerId = null,
        bool Desc = false);
}
