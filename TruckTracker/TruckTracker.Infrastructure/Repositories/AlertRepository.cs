using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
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
}
