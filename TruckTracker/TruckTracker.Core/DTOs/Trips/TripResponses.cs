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
}
