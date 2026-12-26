using FluentValidation;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Repositories;
using TruckTracker.Core.Services;
using TruckTracker.Core.Mappings;

namespace TruckTracker.Infrastructure.Services;

public class TripService(
    ITripRepository trips,
    IValidator<CreateTripRequest> validator,
    IValidator<AssignTripRequest> assignValidator,
    IValidator<CancelTripRequest> cancelValidator,
    INotificationService notifications) : ITripService
{
    public async Task<TripResponseDto> CreateAsync(CreateTripRequest request)
    {
        await validator.ValidateAndThrowAsync(request);

        var customer = await trips.GetCustomerAsync(request.CustomerId)
            ?? throw new NotFoundException($"Customer {request.CustomerId} was not found.");
        if (!customer.IsActive)
            throw new BadRequestException("An inactive customer cannot be chosen for a new trip.");

        var reference = request.Reference.Trim();
        if (await trips.ReferenceExistsAsync(reference))
            throw new ConflictException($"A trip with reference {reference} already exists.");

        var zoneIds = request.Stops.Select(s => s.ZoneId).Distinct().ToList();
        var zones = await trips.GetZonesAsync(zoneIds);
        if (zones.Count != zoneIds.Count)
            throw new BadRequestException("One or more stops point to a zone that does not exist.");

        foreach (var zone in zones)
        {
            if (zone.Type == ZoneType.Restricted)
                throw new BadRequestException($"Zone '{zone.Name}' is Restricted and cannot be a stop.");

            if (zone.Type == ZoneType.Delivery && zone.CustomerId != customer.Id)
                throw new BadRequestException(
                    $"Delivery zone '{zone.Name}' does not belong to {customer.Name}.");
        }

        if (!zones.Any(z => z.Type == ZoneType.Delivery))
            throw new BadRequestException("A trip needs at least one Delivery stop.");

        var trip = new Trip
        {
            Reference = reference,
            CustomerId = customer.Id,

            CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? customer.Name : request.CustomerName.Trim(),
            CustomerPhone = string.IsNullOrWhiteSpace(request.CustomerPhone) ? customer.Phone : request.CustomerPhone.Trim(),
            CustomerEmail = string.IsNullOrWhiteSpace(request.CustomerEmail) ? customer.Email : request.CustomerEmail.Trim(),

            PlannedStart = request.PlannedStart.ToUniversalTime(),
            ExpectedArrival = request.ExpectedArrival.ToUniversalTime(),

            Status = TripStatus.Planned,
            TrackingToken = TrackingTokens.New(),

            Stops = request.Stops
                .Select(s => new TripStop { ZoneId = s.ZoneId, Sequence = s.Sequence })
                .ToList()
        };

        await trips.CreateAsync(trip);

        return await GetByIdAsync(trip.Id);
    }

    public Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery query) => trips.GetPagedAsync(query);

    public async Task<TripDetailsDto> GetDetailsAsync(int id)
    {
        var trip = await trips.GetDetailsAsync(id)
            ?? throw new NotFoundException($"Trip {id} was not found.");

        return new TripDetailsDto(
            trip.ToDto(), trip.Truck?.PlateNumber, trip.Driver?.FullName,
            trip.StartedAt, trip.DeliveredAt,
            await trips.GetAlertsAsync(id), await trips.GetRouteAsync(id));
    }

    public async Task<TripResponseDto> GetByIdAsync(int id)
    {
        var trip = await trips.GetWithStopsAsync(id)
            ?? throw new NotFoundException($"Trip {id} was not found.");
        return trip.ToDto();
    }

    public async Task<TripResponseDto> AssignAsync(int tripId, AssignTripRequest request)
    {
        await assignValidator.ValidateAndThrowAsync(request);

        var trip = await trips.GetByIdAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");
        if (trip.Status != TripStatus.Planned)
            throw new BadRequestException($"Only a Planned trip can be assigned. This trip is {trip.Status}.");

        var truck = await trips.GetTruckAsync(request.TruckId)
            ?? throw new NotFoundException($"Truck {request.TruckId} was not found.");
        if (truck.Status != TruckStatus.Available)
            throw new BadRequestException($"Truck {truck.PlateNumber} is {truck.Status}, not Available.");

        var driver = await trips.GetDriverAsync(request.DriverId)
            ?? throw new NotFoundException($"User {request.DriverId} was not found.");
        if (driver.Role.Name != Roles.Driver)
            throw new BadRequestException($"{driver.FullName} is not a driver.");
        if (!driver.IsActive)
            throw new BadRequestException($"{driver.FullName}'s account is deactivated.");

        await EnsureFreeAsync(truck.Id, driver.Id, trip.Id);

        trip.TruckId = truck.Id;
        trip.DriverId = driver.Id;
        await trips.UpdateAsync(trip);

        return await GetByIdAsync(trip.Id);
    }

    public async Task<TripResponseDto> DispatchAsync(int tripId)
    {
        var trip = await trips.GetByIdAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        if (trip.Status != TripStatus.Planned)
            throw new BadRequestException($"Only a Planned trip can be dispatched. This trip is {trip.Status}.");

        if (trip.TruckId is null || trip.DriverId is null)
            throw new BadRequestException("Assign a truck and a driver first.");

        var truck = await trips.GetTruckAsync(trip.TruckId.Value)
            ?? throw new NotFoundException($"Truck {trip.TruckId} was not found.");
        if (truck.Status != TruckStatus.Available)
            throw new BadRequestException($"Truck {truck.PlateNumber} is {truck.Status}, not Available.");

        var driver = await trips.GetDriverAsync(trip.DriverId.Value)
            ?? throw new NotFoundException($"User {trip.DriverId} was not found.");
        if (!driver.IsActive)
            throw new BadRequestException($"{driver.FullName}'s account is deactivated.");

        await EnsureFreeAsync(truck.Id, driver.Id, trip.Id);

        trip.Status = TripStatus.Dispatched;
        await trips.UpdateAsync(trip);

        await notifications.NotifyUserAsync(
            trip.DriverId!.Value,
            "Trip assigned",
            $"Trip {trip.Reference} is dispatched to you. Planned start {trip.PlannedStart:dd MMM HH:mm} UTC.",
            $"/driver/trips/{trip.Id}");

        return await GetByIdAsync(trip.Id);
    }

    public async Task<TripResponseDto> CloseAsync(int tripId)
    {
        var trip = await trips.GetWithTruckAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        if (trip.Status != TripStatus.Delivered)
            throw new BadRequestException($"Only a Delivered trip can be closed. This trip is {trip.Status}.");

        trip.Status = TripStatus.Completed;

        trip.CompletedAt = DateTime.UtcNow;

        if (trip.Truck is not null)
            trip.Truck.Status = TruckStatus.Available;

        await trips.UpdateAsync(trip);

        return await GetByIdAsync(trip.Id);
    }

    public async Task<TripResponseDto> CancelAsync(int tripId, CancelTripRequest request)
    {
        await cancelValidator.ValidateAndThrowAsync(request);

        var trip = await trips.GetByIdAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        if (trip.Status != TripStatus.Planned && trip.Status != TripStatus.Dispatched)
            throw new BadRequestException(
                $"Only a Planned or Dispatched trip can be cancelled. This trip is {trip.Status}.");

        trip.Status = TripStatus.Cancelled;
        trip.CancelReason = request.Reason.Trim();

        await trips.UpdateAsync(trip);

        if (trip.DriverId is not null)
            await notifications.NotifyUserAsync(
                trip.DriverId.Value,
                "Trip cancelled",
                $"Trip {trip.Reference} was cancelled: {trip.CancelReason}",
                $"/driver/trips/{trip.Id}");

        return await GetByIdAsync(trip.Id);
    }

    private async Task EnsureFreeAsync(int truckId, int driverId, int tripId)
    {
        if (await trips.IsTruckBusyAsync(truckId, tripId))
            throw new ConflictException("This truck is already on a Dispatched or In Transit trip.");
        if (await trips.IsDriverBusyAsync(driverId, tripId))
            throw new ConflictException("This driver is already on a Dispatched or In Transit trip.");
    }
}
