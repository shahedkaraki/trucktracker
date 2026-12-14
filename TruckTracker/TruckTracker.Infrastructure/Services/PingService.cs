using FluentValidation;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using static TruckTracker.Core.DTOs.Pings.PingsDtos;

namespace TruckTracker.Infrastructure.Services;

public class PingService(
    IPingRepository pingRepo,
    IDriverTripRepository driverTripRepo,
    IAlertService alertService,
    IValidator<CreatePingDto> validator) : IPingService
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

        // section 5.1
        var ping = await pingRepo.CreateAsync(new LocationPing
        {
            TripId = trip.Id,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude,
            SpeedKmh = dto.SpeedKmh,
            RecordedAt = dto.RecordedAt?.ToUniversalTime() ?? DateTime.UtcNow
        });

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

    public Task<List<PingResponseDto>> GetForTripAsync(int tripId) =>
        pingRepo.GetForTripAsync(tripId);
}