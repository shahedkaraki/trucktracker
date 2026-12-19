using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Audit;

namespace TruckTracker.Core.Interfaces;

public interface IAuditLogRepository
{
    Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQuery query);
}