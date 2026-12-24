using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Audit;

namespace TruckTracker.Core.Repositories;

public interface IAuditLogRepository
{
    Task<PagedResult<AuditLogDto>> GetPagedAsync(AuditLogQuery query);
}