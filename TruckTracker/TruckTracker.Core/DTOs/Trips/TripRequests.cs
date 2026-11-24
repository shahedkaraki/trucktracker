using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.DTOs.Trips
{
    // ------------------------------------------------------------------------
    // TRIP REQUEST DTOs  (Day 1, FR-10 / FR-11 / FR-12)
    //
    // A "request" DTO is the JSON body the CLIENT (Angular / Swagger) sends to the API.
    // They are C# records: short, read-only classes made for carrying data.
    // The compiler generates the constructor, the properties and equality from the
    // parameter list, so each line below is a complete class.
    //
    // Rules for the whole team:
    //   * A request NEVER contains Status, Id of the trip, TrackingToken or dates the
    //     system sets itself. The service layer decides those (brief, section 5:
    //     "Do not let the client set a status directly").
    //   * These DTOs only describe the SHAPE of the data. They are checked by the
    //     validators in Core/Validators/TripValidators.cs.
    //   * The controller receives them, the service uses them (from day 4), and the
    //     database entities (Trip, TripStop) are built from them. The client never
    //     sees or sends the entities directly (Lecture 6, DTOs).
    // ------------------------------------------------------------------------

    /// <summary>
    /// One stop of a new trip: which zone the truck must visit and the position of
    /// that stop in the route. It becomes one row of the TripStop table later
    /// (the many-to-many link between Trip and Zone in brief section 4).
    /// </summary>
    /// <param name="ZoneId">Id of the Zone (customer location, warehouse...) to visit.</param>
    /// <param name="Sequence">Order of the stop in the route: 1 = first stop, 2 = second...</param>
    public record CreateTripStopRequest(int ZoneId, int Sequence);

    /// <summary>
    /// FR-10: a dispatcher creates a trip. This is the body of the "create trip"
    /// endpoint. The new trip always starts with status Planned; the service sets
    /// that, so there is no Status field here.
    /// </summary>
    /// <param name="CustomerId">Id of the customer the trip is for (must be an active customer; checked in the service on days 4-5).</param>
    /// <param name="Reference">Trip reference number typed by the dispatcher (for example "TRK-001").</param>
    /// <param name="PlannedStart">When the trip is planned to start. Must be sent in UTC (brief: store all dates in UTC).</param>
    /// <param name="ExpectedArrival">When the trip should arrive. Must be after PlannedStart.</param>
    /// <param name="Stops">The ordered list of stops. At least one is required.</param>
    /// <param name="CustomerName">OPTIONAL. If empty, the service copies the name from the customer. If filled, it applies to this trip only.</param>
    /// <param name="CustomerPhone">OPTIONAL. Same rule as CustomerName.</param>
    /// <param name="CustomerEmail">OPTIONAL. Same rule as CustomerName. Used to email the tracking link (FR-24).</param>
    public record CreateTripRequest(
           int CustomerId,
           string Reference,
           DateTime PlannedStart,
           DateTime ExpectedArrival,
           List<CreateTripStopRequest> Stops,
           // "string?" means the value may be null. "= null" is the default value,
           // so the client can leave these three fields out of the JSON.
           string? CustomerName = null,
           string? CustomerPhone = null,
           string? CustomerEmail = null);

    /// <summary>
    /// FR-11: the dispatcher assigns a truck and a driver to a trip.
    /// The service checks that the truck is Available, the driver is active, and that
    /// neither is already on another Dispatched / InTransit trip (409 Conflict).
    /// </summary>
    /// <param name="TruckId">Id of the truck to assign.</param>
    /// <param name="DriverId">Id of the driver (a User with the Driver role) to assign.</param>
    public record AssignTripRequest(int TruckId, int DriverId);

    /// <summary>
    /// Cancel a trip (brief section 5.1: only a Planned or Dispatched trip can be
    /// cancelled, and a reason is required). The reason is saved in Trip.CancelReason.
    /// </summary>
    /// <param name="Reason">Why the trip is cancelled. Required, maximum 500 characters.</param>
    public record CancelTripRequest(string Reason);
}
