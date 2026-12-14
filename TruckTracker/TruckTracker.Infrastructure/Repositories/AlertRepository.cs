using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Interfaces;
using TruckTracker.Infrastructure.Data;

namespace TruckTracker.Infrastructure.Repositories;

public class AlertRepository(AppDbContext db) : IAlertRepository
{
    public Task<bool> HasRecentOpenAsync(int tripId, AlertType type, DateTime since) =>
        db.Alerts.AnyAsync(a => a.TripId == tripId && a.Type == type
            && a.Status == AlertStatus.Open && a.CreatedAt >= since);

    public async Task<Alert> CreateAsync(Alert alert)
    {
        db.Alerts.Add(alert);
        await db.SaveChangesAsync();
        return alert;
    }

    public Task<List<Zone>> GetRestrictedZonesAsync() =>
        db.Zones.AsNoTracking().Where(z => z.Type == ZoneType.Restricted).ToListAsync();

    public async Task<PagedResult<AlertResponseDto>> GetPagedAsync(AlertQuery q)
    {
        // Read-only listing query; AsNoTracking avoids change-tracking overhead.
        var query = db.Alerts.AsNoTracking().AsQueryable();

        if (q.Status is not null) query = query.Where(a => a.Status == q.Status);
        if (q.Type is not null) query = query.Where(a => a.Type == q.Type);
        if (q.TripId is not null) query = query.Where(a => a.TripId == q.TripId);

        var page = Math.Max(q.Page, 1);
        // Clamp page size to 1..50 to keep responses bounded.
        var size = Math.Clamp(q.PageSize, 1, 50);
        var total = await query.CountAsync();

        var rows = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((page - 1) * size)
            .Take(size)
            .Select(a => new
            {
                a.Id,
                a.TripId,
                a.Trip.Reference,
                a.Type,
                a.Status,
                a.Message,
                a.Latitude,
                a.Longitude,
                a.CreatedAt,
                HandledBy = a.HandledBy != null ? a.HandledBy.FullName : null,
                a.HandledAt,
                a.ResolutionNote
            })
            .ToListAsync();

        // Convert enums with ToString() in memory after the query because EF Core cannot translate it to SQL.
        var items = rows.Select(r => new AlertResponseDto(
            r.Id,
            r.TripId,
            r.Reference,
            r.Type.ToString(),
            r.Status.ToString(),
            r.Message,
            r.Latitude,
            r.Longitude,
            r.CreatedAt,
            r.HandledBy,
            r.HandledAt,
            r.ResolutionNote)).ToList();

        return new PagedResult<AlertResponseDto>(items, page, size, total);
    }

    public Task<Alert?> GetByIdAsync(int id) =>
        db.Alerts.FirstOrDefaultAsync(a => a.Id == id);

    public async Task UpdateAsync(Alert alert)
    {
        db.Alerts.Update(alert);
        await db.SaveChangesAsync();
    }
}