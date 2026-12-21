using FluentValidation;
using System.Net.NetworkInformation;
using TruckTracker.Core.DTOs.Live;
using TruckTracker.Core.DTOs.Pings;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;

namespace TruckTracker.Infrastructure.Services;

public class PingService(
    IPingRepository pingRepo,
    IDriverTripRepository driverTripRepo,
    IAlertService alertService, IGeoService geo,
    IValidator<CreatePingDto> validator,
    INotificationService notification,
    ILiveUpdates live) : IPingService
{
    public async Task<PingResponseDto> RecordAsync(int tripId, int driverId, CreatePingDto dto)
    {
        await validator.ValidateAndThrowAsync(dto);

        var trip = await driverTripRepo.GetWithTruckAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        if (trip.DriverId != driverId)
            throw new ForbiddenException("This trip is not assigned to you.");

        if (trip.Status != TripStatus.InTransit)
            throw new BadRequestException("Pings are accepted only for a trip that is In Transit.");

        var ping = await pingRepo.CreateAsync(new LocationPing
        {
            TripId = trip.Id,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            SpeedKmh = dto.SpeedKmh,
            RecordedAt = dto.RecordedAt?.ToUniversalTime() ?? DateTime.UtcNow
        });

        var openStops = await pingRepo.GetOpenStopsAsync(trip.Id);
        var arrived = openStops.Where(s => geo.IsInside(ping.Latitude, ping.Longitude, s.Zone)).ToList();
        foreach (var stop in arrived)
        {
            stop.ArrivedAt = ping.RecordedAt;
        }
        if (arrived.Count > 0) 
            await pingRepo.SaveChangesAsync();
        foreach (var stop in arrived)
            await notification.NotifyDispatchersAsync("Stop arrived",
                $"Trip {trip.Reference} arrived at {stop.Zone.Name}.", $"/trips/{trip.Id}");

        await alertService.CheckPingAsync(
            trip.Id,
            ping.Latitude,
            ping.Longitude,
            ping.SpeedKmh,
            ping.RecordedAt);

        await live.PingAsync(new LivePingDto(
            trip.Id,
            trip.Reference,
            trip.TruckId,
            trip.Truck?.PlateNumber,
            ping.Latitude,
            ping.Longitude,
            ping.SpeedKmh,
            ping.RecordedAt));

        return new PingResponseDto(
            ping.Id,
            ping.TripId,
            ping.Latitude,
            ping.Longitude,
            ping.SpeedKmh,
            ping.RecordedAt);
    }

    public async Task<List<PingResponseDto>> GetForTripAsync(int tripId)
    {
        if (!await pingRepo.TripExistsAsync(tripId))
            throw new NotFoundException($"Trip {tripId} was not found.");
        return await pingRepo.GetForTripAsync(tripId);
    }

    private static readonly TimeSpan ReplayStep = TimeSpan.FromSeconds(10);  

    private static readonly TimeSpan ReplayStep = TimeSpan.FromSeconds(10);   
    public async Task<TripReplayDto> GetReplayAsync(int tripId)
    {
        var trip = await pingRepo.GetTripForReplayAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");
        if (trip.Status != TripStatus.Delivered && trip.Status != TripStatus.Completed)
            throw new BadRequestException($"Replay is available once the trip is Delivered or Completed.This trip is { trip.Status }.");
    
        var points = Thin(await pingRepo.GetReplayPointsAsync(tripId), ReplayStep);
        var alerts = await pingRepo.GetReplayAlertsAsync(tripId);
        return new TripReplayDto(trip.Id, trip.Reference, trip.StartedAt, trip.DeliveredAt, points,
    alerts);
    }
    public static List<ReplayPointDto> Thin(List<ReplayPointDto> points, TimeSpan step)
    {
        var kept = new List<ReplayPointDto>();
        foreach (var p in points)
            if (kept.Count == 0 || p.RecordedAt - kept[^1].RecordedAt >= step)
                kept.Add(p);
        return kept; 
    }
}

