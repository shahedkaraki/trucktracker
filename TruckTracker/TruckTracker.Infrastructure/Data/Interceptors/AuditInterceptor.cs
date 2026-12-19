using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Diagnostics;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Data.Interceptors;

public class AuditInterceptor(ICurrentUser currentUser) : SaveChangesInterceptor
{
    private readonly List<(EntityEntry Entry, string Action, string? Details)> _pending = [];

    public override InterceptionResult<int> SavingChanges(
        DbContextEventData eventData,
        InterceptionResult<int> result)
    {
        Capture(eventData.Context);
        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(
        DbContextEventData eventData,
        InterceptionResult<int> result,
        CancellationToken cancellationToken = default)
    {
        Capture(eventData.Context);
        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    public override int SavedChanges(
        SaveChangesCompletedEventData eventData,
        int result)
    {
        var logs = TakeLogs();

        if (logs.Count > 0 && eventData.Context is not null)
        {
            eventData.Context.Set<AuditLog>().AddRange(logs);
            eventData.Context.SaveChanges();
        }

        return base.SavedChanges(eventData, result);
    }

    public override async ValueTask<int> SavedChangesAsync(
        SaveChangesCompletedEventData eventData,
        int result,
        CancellationToken cancellationToken = default)
    {
        var logs = TakeLogs();

        if (logs.Count > 0 && eventData.Context is not null)
        {
            eventData.Context.Set<AuditLog>().AddRange(logs);
            await eventData.Context.SaveChangesAsync(cancellationToken);
        }

        return await base.SavedChangesAsync(eventData, result, cancellationToken);
    }

    public override void SaveChangesFailed(DbContextErrorEventData eventData)
    {
        _pending.Clear();
    }

    public override Task SaveChangesFailedAsync(
        DbContextErrorEventData eventData,
        CancellationToken cancellationToken = default)
    {
        _pending.Clear();
        return Task.CompletedTask;
    }

    private void Capture(DbContext? db)
    {
        if (db is null || currentUser.UserId is null)
            return;

        foreach (var e in db.ChangeTracker.Entries())
        {
            switch (e.Entity)
            {
                case Trip trip when e.State == EntityState.Added:
                    Remember(e, "TripCreated", $"Reference {trip.Reference}");
                    break;

                case Trip trip when e.State == EntityState.Modified:
                    if (Changed(e, nameof(Trip.TruckId)) ||
                        Changed(e, nameof(Trip.DriverId)))
                    {
                        Remember(e, "TripAssigned",
                            $"Truck {trip.TruckId}, driver {trip.DriverId}");
                    }

                    if (Changed(e, nameof(Trip.Status)) &&
                        trip.Status == TripStatus.Cancelled)
                    {
                        Remember(e, "TripCancelled", trip.CancelReason);
                    }
                    break;

                case User user when e.State == EntityState.Modified:
                    if (Changed(e, nameof(User.RoleId)))
                    {
                        Remember(e, "RoleChanged",
                            $"{user.Email}: role {Original(e, nameof(User.RoleId))} -> {user.RoleId}");
                    }

                    if (Changed(e, nameof(User.IsActive)) && !user.IsActive)
                    {
                        Remember(e, "UserDeactivated", user.Email);
                    }
                    break;

                case Alert alert when e.State == EntityState.Modified:
                    if (Changed(e, nameof(Alert.Status)) &&
                        alert.Status == AlertStatus.Resolved)
                    {
                        Remember(e, "AlertResolved", alert.ResolutionNote);
                    }
                    break;

                case Zone zone when e.State is EntityState.Added
                    or EntityState.Modified or EntityState.Deleted:
                    Remember(e, $"Zone{e.State}", zone.Name);
                    break;
            }
        }
    }

    private void Remember(EntityEntry entry, string action, string? details)
    {
        _pending.Add((entry, action, details));
    }

    private static bool Changed(EntityEntry e, string property)
    {
        var p = e.Property(property);
        return !Equals(p.OriginalValue, p.CurrentValue);
    }

    private static object? Original(EntityEntry e, string property)
    {
        return e.Property(property).OriginalValue;
    }

    private List<AuditLog> TakeLogs()
    {
        var logs = _pending.Select(p => new AuditLog
        {
            UserId = currentUser.UserId,
            Action = p.Action,
            EntityName = p.Entry.Metadata.ClrType.Name,
            EntityId = p.Entry.Property("Id").CurrentValue?.ToString() ?? "",
            Details = p.Details is { Length: > 1000 }
                ? p.Details[..1000]
                : p.Details,
            Timestamp = DateTime.UtcNow
        }).ToList();

        _pending.Clear();

        return logs;
    }
}
