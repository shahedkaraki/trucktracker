using FluentValidation;
using TruckTracker.Core.Constants;
using TruckTracker.Core.DTOs;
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
/// WHAT IS NEW (Day 4, FR-11 and FR-12): AssignAsync and DispatchAsync follow the trip
/// lifecycle of brief section 5.1. A trip only moves forward through the allowed steps, and the
/// client never sets the status: it calls an action and the service decides the new status.
///
///   Planned --assign--> Planned (truck and driver saved) --dispatch--> Dispatched
///
///   Exception              HTTP   When it happens in AssignAsync / DispatchAsync
///   ValidationException    400    the ids in the request are not positive numbers
///   BadRequestException    400    wrong trip status, truck not Available, user is not an active
///                                 driver, or dispatching a trip with no truck/driver yet
///   NotFoundException      404    the trip, the truck or the user does not exist
///   ConflictException      409    the truck or the driver is already on a Dispatched or InTransit trip
///
/// WHAT IS NEW (Day 5, FR-12 close and cancel): the two ways a trip can END.
///
///   Planned ----cancel----> Cancelled   (reason required, final)
///   Dispatched --cancel---> Cancelled   (reason required, final)
///   InTransit -> Delivered              (set later by the driver's app, FR-19/FR-20)
///   Delivered --close-----> Completed   (final; the truck becomes Available again)
///
/// Completed and Cancelled are FINAL: every later change returns 400, because the status checks
/// below only accept the one status each action starts from. "Any other change returns 400"
/// (brief section 5.1) therefore needs no extra code, it comes from those checks.
///
///   Exception              HTTP   When it happens in CloseAsync / CancelAsync
///   ValidationException    400    the cancel reason is empty or longer than 500 characters
///   BadRequestException    400    close: the trip is not Delivered; cancel: not Planned or Dispatched
///   NotFoundException      404    the trip does not exist
///
/// WHAT IS NEW (Day 6, FR-13): GetPagedAsync, the trip list. It only reads, so it has no rules and
/// no exceptions: the filtering, sorting and paging all happen in TripRepository.GetPagedAsync.
///
/// WHAT IS NEW (Day 7, FR-14): GetDetailsAsync, the data of the trip page. It answers 404 for an
/// unknown trip (NotFoundException) and otherwise only reads and combines data.
///
/// FOR THE NEXT STEPS: more trip actions are added to this same class on later days. Follow the same pattern: check the rule, throw the matching exception, never return a
/// status code from here.
/// </summary>
public class TripService(
    ITripRepository trips,
    IValidator<CreateTripRequest> validator,
    IValidator<AssignTripRequest> assignValidator,
    IValidator<CancelTripRequest> cancelValidator) : ITripService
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

    /// <summary>
    /// FR-13: the trip list. There is no business rule here (a list only reads), so the service
    /// just passes the query to the repository, like the truck, customer and zone lists do. The
    /// paging limits (page at least 1, pageSize 1..50) are applied inside the repository.
    /// </summary>
    public Task<PagedResult<TripListItemDto>> GetPagedAsync(TripQuery query) => trips.GetPagedAsync(query);

    /// <summary>
    /// FR-14: builds the trip page. The only rule is "the trip must exist" (404). The rest is
    /// putting four reads together: the trip (header + stops), the alerts and the route.
    /// </summary>
    public async Task<TripDetailsDto> GetDetailsAsync(int id)
    {
        // 1. The trip with its stops, truck and driver. Not found = 404, like GetByIdAsync.
        var trip = await trips.GetDetailsAsync(id)
            ?? throw new NotFoundException($"Trip {id} was not found.");

        // 2. Build the response. ToDto() (Core/Mappings/TripMappings.cs) already turns the trip and its
        //    stops into the TripResponseDto used everywhere else, so the page shows the same trip
        //    data as the other endpoints. "?." gives null when no truck or driver is assigned yet.
        //    The two awaits run one after the other on purpose: both queries use the same
        //    AppDbContext, and a DbContext cannot run two queries at the same time (Lecture 5).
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

    /// <summary>
    /// FR-11: assigns a truck and a driver to a Planned trip. Assigning again (a different truck
    /// or driver) is allowed while the trip is still Planned. The checks run in this order and the
    /// first broken rule stops the request.
    /// </summary>
    public async Task<TripResponseDto> AssignAsync(int tripId, AssignTripRequest request)
    {
        // 1. Shape of the request: both ids must be positive numbers (400).
        await assignValidator.ValidateAndThrowAsync(request);

        // 2. The trip must exist (404) and still be Planned (400): once it is Dispatched or later
        //    the team cannot swap the truck or the driver any more (brief section 5.1).
        var trip = await trips.GetByIdAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");
        if (trip.Status != TripStatus.Planned)
            throw new BadRequestException($"Only a Planned trip can be assigned. This trip is {trip.Status}.");

        // 3. The truck must exist (404) and be Available (400). OnTrip or Maintenance trucks
        //    cannot take a new trip (FR-11).
        var truck = await trips.GetTruckAsync(request.TruckId)
            ?? throw new NotFoundException($"Truck {request.TruckId} was not found.");
        if (truck.Status != TruckStatus.Available)
            throw new BadRequestException($"Truck {truck.PlateNumber} is {truck.Status}, not Available.");

        // 4. The driver must exist (404), have the Driver role (400: a Dispatcher or an Admin is
        //    not a driver) and have an active account (400: a deactivated user cannot work, FR-06).
        var driver = await trips.GetDriverAsync(request.DriverId)
            ?? throw new NotFoundException($"User {request.DriverId} was not found.");
        if (driver.Role.Name != Roles.Driver)
            throw new BadRequestException($"{driver.FullName} is not a driver.");
        if (!driver.IsActive)
            throw new BadRequestException($"{driver.FullName}'s account is deactivated.");

        // 5. Neither of them may already be on another Dispatched or InTransit trip (409).
        await EnsureFreeAsync(truck.Id, driver.Id, trip.Id);

        // 6. Save the choice. The trip stays Planned: only Dispatch changes the status.
        trip.TruckId = truck.Id;
        trip.DriverId = driver.Id;
        await trips.UpdateAsync(trip);

        // Read the trip back with its stops so the response is complete (same as CreateAsync).
        return await GetByIdAsync(trip.Id);
    }

    /// <summary>
    /// FR-12: Planned -> Dispatched (brief section 5.1). The truck and the driver are required,
    /// and are checked for conflicts AGAIN here, because a long time can pass between "assign"
    /// and "dispatch" and another trip may have been dispatched with the same truck meanwhile.
    /// </summary>
    public async Task<TripResponseDto> DispatchAsync(int tripId)
    {
        var trip = await trips.GetByIdAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        // Only a Planned trip can be dispatched. This also makes "Dispatch twice" a 400.
        if (trip.Status != TripStatus.Planned)
            throw new BadRequestException($"Only a Planned trip can be dispatched. This trip is {trip.Status}.");

        // "Truck and driver required" (brief section 5.1).
        if (trip.TruckId is null || trip.DriverId is null)
            throw new BadRequestException("Assign a truck and a driver first.");

        await EnsureFreeAsync(trip.TruckId.Value, trip.DriverId.Value, trip.Id);

        trip.Status = TripStatus.Dispatched;
        await trips.UpdateAsync(trip);

        // Later (after FR-24 notifications): tell the driver "a trip was assigned to you".
        return await GetByIdAsync(trip.Id);
    }

    /// <summary>
    /// FR-12: Delivered -> Completed (brief section 5.1). This is the dispatcher's last step after
    /// the driver delivered the goods. Two things happen together: the trip is finished and the
    /// truck becomes free for the next trip.
    /// </summary>
    public async Task<TripResponseDto> CloseAsync(int tripId)
    {
        // Loads the trip AND its truck, because the truck's status changes below.
        var trip = await trips.GetWithTruckAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        // Only a Delivered trip can be closed. Planned, Dispatched and InTransit are not finished
        // yet; Completed and Cancelled are already final (so closing twice is a 400 too).
        if (trip.Status != TripStatus.Delivered)
            throw new BadRequestException($"Only a Delivered trip can be closed. This trip is {trip.Status}.");

        trip.Status = TripStatus.Completed;

        // Brief section 4: the tracking link expires 24 hours after CompletedAt. Stored in UTC,
        // like every date in the project (PostgreSQL rejects other kinds, Lecture 4).
        trip.CompletedAt = DateTime.UtcNow;

        // The truck is free again. It is null only for a trip that never had a truck, which
        // cannot normally be Delivered, so this check is just a safety net.
        if (trip.Truck is not null)
            trip.Truck.Status = TruckStatus.Available;

        // One SaveChanges saves the trip AND the truck together (one database transaction):
        // the truck can never stay OnTrip while its trip is already Completed.
        await trips.UpdateAsync(trip);

        // Read it back with its stops so the response is complete (same as the other actions).
        return await GetByIdAsync(trip.Id);
    }

    /// <summary>
    /// FR-12: Planned or Dispatched -> Cancelled (brief section 5.1). The dispatcher must say why,
    /// and the reason is kept on the trip (Trip.CancelReason) for the history.
    /// </summary>
    public async Task<TripResponseDto> CancelAsync(int tripId, CancelTripRequest request)
    {
        // 1. Shape of the request: the reason must not be empty and at most 500 characters (400).
        //    Checked first so an empty reason is a 400 even before the trip is looked up.
        await cancelValidator.ValidateAndThrowAsync(request);

        // 2. The trip must exist (404).
        var trip = await trips.GetByIdAsync(tripId)
            ?? throw new NotFoundException($"Trip {tripId} was not found.");

        // 3. Only a Planned or Dispatched trip can be cancelled (400). Once the truck is moving
        //    (InTransit) or the goods were delivered, cancelling makes no sense; and a Cancelled or
        //    Completed trip is final, so cancelling it again is a 400 as well.
        if (trip.Status != TripStatus.Planned && trip.Status != TripStatus.Dispatched)
            throw new BadRequestException(
                $"Only a Planned or Dispatched trip can be cancelled. This trip is {trip.Status}.");

        trip.Status = TripStatus.Cancelled;
        trip.CancelReason = request.Reason.Trim();   // Trim: "  broken truck  " is saved as "broken truck"

        // The truck stays Available: assigning and dispatching never changed its status (only the
        // driver starting the trip does, later), and a Cancelled trip no longer counts as "busy"
        // in IsTruckBusyAsync / IsDriverBusyAsync, so both are free for another trip right away.
        await trips.UpdateAsync(trip);

        // Later (after Hourieh's FR-24 notifications): tell the driver the trip was cancelled.
        return await GetByIdAsync(trip.Id);
    }

    /// <summary>
    /// Shared by Assign and Dispatch: throws 409 if the truck or the driver is on ANOTHER trip
    /// that is Dispatched or InTransit (FR-11). tripId is excluded so a trip never blocks itself.
    /// </summary>
    private async Task EnsureFreeAsync(int truckId, int driverId, int tripId)
    {
        if (await trips.IsTruckBusyAsync(truckId, tripId))
            throw new ConflictException("This truck is already on a Dispatched or In Transit trip.");
        if (await trips.IsDriverBusyAsync(driverId, tripId))
            throw new ConflictException("This driver is already on a Dispatched or In Transit trip.");
    }
}
