using FluentValidation;
using System.Net.NetworkInformation;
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
    IValidator<CreatePingDto> validator) : IPingService
{
    public async Task<PingResponseDto> RecordAsync(int tripId, int driverId, CreatePingDto dto)
    {
        // Validate input payload first.
        await validator.ValidateAndThrowAsync(dto);

        // Ensure the trip exists and belongs to the authenticated driver.
        var trip = await driverTripRepo.GetWithTruckAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        if (trip.DriverId != driverId)
            throw new ForbiddenException("This trip is not assigned to you.");

        // section 5.1
        if (trip.Status != TripStatus.InTransit)
            throw new BadRequestException("Pings are accepted only for a trip that is In Transit.");

        // Persist the incoming location ping with UTC timestamp.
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
            // FR-19: the system decides
            // Later: notify dispatchers "Stop arrived" (Hourieh's FR-24)
        }
        if (arrived.Count > 0) 
            await pingRepo.SaveChangesAsync();

        // Every ping is checked for alerts - Rooa's service.
        await alertService.CheckPingAsync(
            trip.Id,
            ping.Latitude,
            ping.Longitude,
            ping.SpeedKmh,
            ping.RecordedAt);

        // Later: push the ping to dispatchers with SignalR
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
        // Ensure the trip exists.
        if (!await pingRepo.TripExistsAsync(tripId))
            throw new NotFoundException($"Trip {tripId} was not found.");
        return await pingRepo.GetForTripAsync(tripId);
    }
}