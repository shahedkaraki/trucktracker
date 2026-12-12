using System;
using System.Collections.Generic;
using System.Text;

namespace TruckTracker.Core.DTOs.Trips
{
    // ------------------------------------------------------------------------
    // TRIP RESPONSE DTOs  (Day 1, FR-13 / FR-14)
    //
    // A "response" DTO is the JSON the API sends BACK to the client.
    // We never return the database entities (Trip, TripStop) directly: a DTO lets us
    // send only the fields the screen needs, hide internal fields, and keep the API
    // contract stable even if the database changes (Lecture 6, DTOs).
    //
    // Enum values (zone type, trip status) are sent as strings such as "Restricted"
    // or "InTransit", so the JSON is readable and Angular does not need number codes.
    //
    // Day 10 adds the full "trip details" DTO (FR-14). Today only the pieces the
    // team needs early are defined.
    // ------------------------------------------------------------------------

    /// <summary>
    /// One stop of a trip as shown to the client: the zone, its place in the route,
    /// and what happened there. Maps to a TripStop row plus its Zone.
    /// </summary>
    /// <param name="ZoneId">Id of the zone of this stop.</param>
    /// <param name="ZoneName">Name of the zone, so the screen does not need a second request.</param>
    /// <param name="ZoneType">Type of the zone as text (for example "Warehouse" or "Restricted").</param>
    /// <param name="Sequence">Order of the stop in the route (1 = first).</param>
    /// <param name="ArrivedAt">UTC time the truck arrived (FR-19). Null until the truck reaches the stop.</param>
    /// <param name="ReceiverName">Proof of delivery (FR-20): who received the goods. Null until recorded.</param>
    /// <param name="PodPhotoUrl">Proof of delivery (FR-20): URL of the saved photo. Null until recorded.</param>
    public record TripStopDto(
        int ZoneId, string ZoneName, string ZoneType, int Sequence,
        DateTime? ArrivedAt, string? ReceiverName, string? PodPhotoUrl);

    /// <summary>
    /// FR-13: ONE ROW of the trip list. It is deliberately small and flat, because a
    /// list page shows many trips and does not need every detail. The list endpoint
    /// returns these inside a PagedResult (page, pageSize, totalCount, items).
    /// </summary>
    /// <param name="Id">Trip id.</param>
    /// <param name="Reference">Trip reference number.</param>
    /// <param name="CustomerName">Customer name shown in the list.</param>
    /// <param name="TruckPlate">Plate number of the assigned truck. Null while the trip has no truck yet (Planned).</param>
    /// <param name="DriverName">Full name of the assigned driver. Null while the trip has no driver yet.</param>
    /// <param name="PlannedStart">Planned start time (UTC).</param>
    /// <param name="ExpectedArrival">Expected arrival time (UTC).</param>
    /// <param name="Status">Trip status as text: Planned, Dispatched, InTransit, Delivered, Completed or Cancelled.</param>
    public record TripListItemDto(
           int Id, string Reference, string CustomerName,
           string? TruckPlate, string? DriverName,
           DateTime PlannedStart, DateTime ExpectedArrival, string Status);

    /// <summary>
    /// FR-10: the trip as returned after it is created (and by GET /api/trips/{id}).
    /// It is a flat copy of the Trip entity plus its stops; the entity itself is never
    /// returned to the client (Lecture 6: entities are private, DTOs are the public contract).
    /// </summary>
    /// <param name="Id">Trip id.</param>
    /// <param name="Reference">Trip reference number, unique.</param>
    /// <param name="CustomerId">Id of the customer the trip is for.</param>
    /// <param name="CustomerName">Customer name used for THIS trip (copied from the customer or typed by the dispatcher).</param>
    /// <param name="CustomerPhone">Customer phone used for this trip.</param>
    /// <param name="CustomerEmail">Customer email used for this trip (the tracking link is emailed here, FR-24).</param>
    /// <param name="TruckId">Assigned truck, or null until FR-11 (assign).</param>
    /// <param name="DriverId">Assigned driver, or null until FR-11 (assign).</param>
    /// <param name="PlannedStart">Planned start (UTC).</param>
    /// <param name="ExpectedArrival">Expected arrival (UTC).</param>
    /// <param name="Status">Lifecycle status as text. A new trip is "Planned".</param>
    /// <param name="TrackingToken">Random token for the public tracking link (FR-23).</param>
    /// <param name="Stops">The stops in route order (by Sequence).</param>
    public record TripResponseDto(
        int Id, string Reference, int CustomerId,
        string CustomerName, string CustomerPhone, string CustomerEmail,
        int? TruckId, int? DriverId,
        DateTime PlannedStart, DateTime ExpectedArrival,
        string Status, string TrackingToken,
        List<TripStopDto> Stops);

    // ------------------------------------------------------------------------
    // TRIP PAGE DTOs  (Day 7, FR-14 "The trip page")
    //
    // GET /api/trips/{id}/details returns ONE object with everything the Angular trip page needs,
    // so the page makes a single request instead of four (trip, stops, alerts, route):
    //
    //   TripDetailsDto
    //     |- Trip        the same TripResponseDto as GET /api/trips/{id} (includes the ordered stops
    //     |              with their ArrivedAt time, receiver name and photo)
    //     |- TruckPlate / DriverName   readable names, so the page does not need the ids
    //     |- StartedAt / DeliveredAt   when the driver started and finished the trip
    //     |- Alerts      TripAlertDto list, oldest first
    //     '- Route       RoutePointDto list = the saved GPS pings, oldest first (draws the line on the map)
    // ------------------------------------------------------------------------

    /// <summary>
    /// FR-14: one alert of the trip, as shown on the trip page (the alert raised by the system,
    /// FR-21). Type and Status are sent as text, like every enum in this project.
    /// </summary>
    /// <param name="Id">Alert id.</param>
    /// <param name="Type">"Speeding" or "RestrictedZone".</param>
    /// <param name="Status">"Open", "Acknowledged" or "Resolved" (brief section 5.2).</param>
    /// <param name="Message">Readable text, for example "Speed 104 km/h is above the 90 km/h limit."</param>
    /// <param name="CreatedAt">When the system raised the alert (UTC).</param>
    public record TripAlertDto(int Id, string Type, string Status, string Message, DateTime CreatedAt);

    /// <summary>
    /// FR-14: one point of the route travelled so far. It is a saved location ping (FR-17) reduced
    /// to what the map needs. Joined in time order, the points draw the truck's path.
    /// </summary>
    /// <param name="Latitude">Latitude in degrees.</param>
    /// <param name="Longitude">Longitude in degrees.</param>
    /// <param name="SpeedKmh">The truck's speed at this point, in km/h.</param>
    /// <param name="RecordedAt">When the GPS device recorded this position (UTC).</param>
    public record RoutePointDto(double Latitude, double Longitude, double SpeedKmh, DateTime RecordedAt);

    /// <summary>
    /// FR-14: everything the trip page shows, in one response (see the diagram above).
    /// </summary>
    /// <param name="Trip">The trip with its ordered stops (same shape as GET /api/trips/{id}).</param>
    /// <param name="TruckPlate">Plate number of the assigned truck. Null while no truck is assigned.</param>
    /// <param name="DriverName">Full name of the assigned driver. Null while no driver is assigned.</param>
    /// <param name="StartedAt">When the driver started the trip (FR-15). Null until then.</param>
    /// <param name="DeliveredAt">When the trip was delivered (FR-20). Null until then.</param>
    /// <param name="Alerts">The trip's alerts, oldest first. Empty list if there are none.</param>
    /// <param name="Route">The saved pings, oldest first. Empty list if the truck has not sent any.</param>
    public record TripDetailsDto(
        TripResponseDto Trip, string? TruckPlate, string? DriverName,
        DateTime? StartedAt, DateTime? DeliveredAt,
        List<TripAlertDto> Alerts, List<RoutePointDto> Route);
}
