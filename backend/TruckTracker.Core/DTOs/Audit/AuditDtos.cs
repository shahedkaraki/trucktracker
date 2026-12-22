namespace TruckTracker.Core.DTOs.Audit;

public record AuditLogQuery(
    int Page = 1,
    int PageSize = 20,
    int? UserId = null,
    string? Action = null,
    DateTime? From = null,
    DateTime? To = null);

public record AuditLogDto(
    int Id,
    int? UserId,
    string? UserName,
    string Action,
    string EntityName,
    string EntityId,
    string? Details,
    DateTime Timestamp);