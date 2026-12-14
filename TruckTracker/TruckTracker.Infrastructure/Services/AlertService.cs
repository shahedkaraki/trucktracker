using System;
using System.Linq;
using System.Threading.Tasks;
using FluentValidation;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Alerts;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

// Evaluates incoming GPS pings against speed and restricted-zone rules (FR-21)
// and handles acknowledging and resolving alerts (FR-22).
public class AlertService(
    IAlertRepository alerts,
    IGeoService geo,
    IValidator<ResolveAlertDto> resolveValidator) : IAlertService
{
    public const double SpeedLimitKmh = 90;
    private static readonly TimeSpan DuplicateWindow = TimeSpan.FromMinutes(5);

    public async Task CheckPingAsync(int tripId, double latitude, double longitude,
        double speedKmh, DateTime recordedAt)
    {
        // Speeding rule: strictly above the configured speed limit.
        if (speedKmh > SpeedLimitKmh)
            await RaiseAsync(tripId, AlertType.Speeding,
                $"Speed {speedKmh:0} km/h is above the {SpeedLimitKmh:0} km/h limit.",
                latitude, longitude, recordedAt);

        // Restricted-zone rule: trigger if the ping falls inside any restricted zone.
        var zones = await alerts.GetRestrictedZonesAsync();
        var zone = zones.FirstOrDefault(z => geo.IsInside(latitude, longitude, z));
        if (zone is not null)
            await RaiseAsync(tripId, AlertType.RestrictedZone,
                $"The truck entered the Restricted zone '{zone.Name}'.", latitude, longitude, recordedAt);
    }

    public Task<PagedResult<AlertResponseDto>> GetPagedAsync(AlertQuery query) =>
        alerts.GetPagedAsync(query);

    public async Task AcknowledgeAsync(int id, int userId)
    {
        var alert = await alerts.GetByIdAsync(id)
            ?? throw new NotFoundException($"Alert {id} was not found.");

        if (alert.Status != AlertStatus.Open)
            throw new BadRequestException($"Only an Open alert can be acknowledged. This alert is {alert.Status}.");

        alert.Status = AlertStatus.Acknowledged;
        alert.HandledById = userId;
        alert.HandledAt = DateTime.UtcNow;

        await alerts.UpdateAsync(alert);
    }

    public async Task ResolveAsync(int id, int userId, ResolveAlertDto dto)
    {
        await resolveValidator.ValidateAndThrowAsync(dto);

        var alert = await alerts.GetByIdAsync(id)
            ?? throw new NotFoundException($"Alert {id} was not found.");

        if (alert.Status != AlertStatus.Acknowledged)
            throw new BadRequestException($"Only an Acknowledged alert can be resolved. This alert is {alert.Status}.");

        alert.Status = AlertStatus.Resolved;
        alert.ResolutionNote = dto.Note.Trim();
        alert.HandledById = userId;
        alert.HandledAt = DateTime.UtcNow;

        await alerts.UpdateAsync(alert);
    }

    private async Task RaiseAsync(int tripId, AlertType type, string message,
        double latitude, double longitude, DateTime at)
    {
        // Suppress duplicate Open alerts of the same type for the trip within the duplicate window.
        if (await alerts.HasRecentOpenAsync(tripId, type, at - DuplicateWindow))
            return;

        await alerts.CreateAsync(new Alert
        {
            TripId = tripId,
            Type = type,
            Message = message,
            Latitude = latitude,
            Longitude = longitude,
            Status = AlertStatus.Open,
            CreatedAt = at
        });
    }
}