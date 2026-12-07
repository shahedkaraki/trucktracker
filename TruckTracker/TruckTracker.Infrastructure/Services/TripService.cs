using FluentValidation;
using TruckTracker.Core.DTOs.Trips;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Enums;
using TruckTracker.Core.Exceptions;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Mappings;

namespace TruckTracker.Infrastructure.Services;

/// <summary>
/// WHAT IS NEW (Day 3, FR-10 "A dispatcher creates a trip"): this class holds the trip
/// business rules (Lecture 3/6).
///
/// HOW A REQUEST TRAVELS (read this first if you are new to the trip code):
///   Swagger / Angular  --POST /api/trips-->  TripsController          (API layer: thin, only roles + HTTP)
///                                              |  calls ITripService
///                                              v
///                                            TripService (THIS FILE)  (Infrastructure: ALL the rules)
///                                              |  asks ITripRepository for data, never touches the database itself
///                                              v
///                                            TripRepository           (Infrastructure: EF Core queries and saves)
///                                              v
///                                            PostgreSQL (tables Trips, TripStops)
///
/// HOW ERRORS WORK: the service throws a custom exception for every broken rule, and the
/// GlobalExceptionHandler (API/Middleware) turns it into the right HTTP status, so no layer
/// needs try/catch:
///
///   Exception              HTTP   When it happens in CreateAsync
///   ValidationException    400    the request shape is wrong (empty reference, no stops, arrival before start ...)
///   BadRequestException    400    a business rule is broken (inactive customer, Restricted zone, zone of another customer ...)
///   NotFoundException      404    the customer (or, in GetByIdAsync, the trip) does not exist
///   ConflictException      409    the trip reference already exists
///
/// FOR THE NEXT STEPS: Assign, Dispatch, Close, Cancel, the paged list and the details page are
/// added to this same class on later days. Follow the same pattern: check the rule, throw the
/// matching exception, never return a status code from here.
/// </summary>
public class TripService(
    ITripRepository trips,
    IValidator<CreateTripRequest> validator) : ITripService
{
    /// <summary>
    /// FR-10: creates a trip for ONE active customer with an ordered list of stops.
    /// The checks run in this order, and the first broken rule stops the request.
    /// </summary>
    public async Task<TripResponseDto> CreateAsync(CreateTripRequest request)
    {
        // 1. Shape of the request (empty values, lengths, dates in order, unique sequences).
        //    Rules from Core/Validators/TripValidators.cs. A failure here is a 400 with an
        //    "errors" object grouped by field name.
        await validator.ValidateAndThrowAsync(request);

        // 2. The customer must exist (404) and be active (400).
        var customer = await trips.GetCustomerAsync(request.CustomerId)
            ?? throw new NotFoundException($"Customer {request.CustomerId} was not found.");
        if (!customer.IsActive)
            throw new BadRequestException("An inactive customer cannot be chosen for a new trip.");

        // 3. The reference must be unique (409). Trimmed first, so " TRK-1 " equals "TRK-1".
        var reference = request.Reference.Trim();
        if (await trips.ReferenceExistsAsync(reference))
            throw new ConflictException($"A trip with reference {reference} already exists.");

        // 4. Every stop must point to a zone that exists (400).
        //    Distinct(): the same zone may appear in two stops, but is loaded only once.
        var zoneIds = request.Stops.Select(s => s.ZoneId).Distinct().ToList();
        var zones = await trips.GetZonesAsync(zoneIds);
        if (zones.Count != zoneIds.Count)
            throw new BadRequestException("One or more stops point to a zone that does not exist.");

        // 5. Zone rules (brief section 3.3 and 5.1).
        foreach (var zone in zones)
        {
            // A Restricted zone is an area trucks must NOT enter, so it can never be a stop.
            if (zone.Type == ZoneType.Restricted)
                throw new BadRequestException($"Zone '{zone.Name}' is Restricted and cannot be a stop.");

            // A Delivery zone belongs to ONE customer: it must be the trip's customer.
            if (zone.Type == ZoneType.Delivery && zone.CustomerId != customer.Id)
                throw new BadRequestException(
                    $"Delivery zone '{zone.Name}' does not belong to {customer.Name}.");
        }

        // A trip needs at least one Delivery stop (a Warehouse alone is not a delivery).
        if (!zones.Any(z => z.Type == ZoneType.Delivery))
            throw new BadRequestException("A trip needs at least one Delivery stop.");

        // 6. Build the entity. The client never sets the status, the token or the creation
        //    time: the service decides them (brief section 5: "do not let the client set a status").
        var trip = new Trip
        {
            Reference = reference,
            CustomerId = customer.Id,

            // Copied from the customer unless the dispatcher typed other contact details
            // for THIS trip only (FR-10). Empty or spaces-only means "use the customer's".
            CustomerName = string.IsNullOrWhiteSpace(request.CustomerName) ? customer.Name : request.CustomerName.Trim(),
            CustomerPhone = string.IsNullOrWhiteSpace(request.CustomerPhone) ? customer.Phone : request.CustomerPhone.Trim(),
            CustomerEmail = string.IsNullOrWhiteSpace(request.CustomerEmail) ? customer.Email : request.CustomerEmail.Trim(),

            // Brief section 4: store every date in UTC (PostgreSQL rejects other kinds, Lecture 4).
            PlannedStart = request.PlannedStart.ToUniversalTime(),
            ExpectedArrival = request.ExpectedArrival.ToUniversalTime(),

            Status = TripStatus.Planned,          // every new trip starts as Planned
            TrackingToken = TrackingTokens.New(), // random and unique, not the trip Id

            Stops = request.Stops
                .Select(s => new TripStop { ZoneId = s.ZoneId, Sequence = s.Sequence })
                .ToList()
        };

        // Saves the trip AND its stops in one go (one SaveChanges = one database transaction, so
        // either everything is saved or nothing is). trip.Id is filled in by PostgreSQL.
        await trips.CreateAsync(trip);

        // Read it back WITH its stops and zones so the response has the zone names. We do not map
        // the in-memory trip directly because its stops do not have their Zone loaded yet.
        return await GetByIdAsync(trip.Id);
    }

    public async Task<TripResponseDto> GetByIdAsync(int id)
    {
        var trip = await trips.GetWithStopsAsync(id)
            ?? throw new NotFoundException($"Trip {id} was not found.");
        return trip.ToDto();
    }
}
