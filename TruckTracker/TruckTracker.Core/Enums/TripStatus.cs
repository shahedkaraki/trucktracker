namespace TruckTracker.Core.Enums;

/// <summary>
/// The lifecycle of a trip (brief section 5.1).
/// The status is NEVER set by the client: only the TripService changes it,
/// and only through the allowed transitions below. Any other change returns 400.
///
///   (create)  -> Planned      a dispatcher creates the trip (FR-10)
///   Planned    -> Dispatched   dispatcher dispatches it; truck and driver required (FR-12)
///   Dispatched -> InTransit    the driver starts the trip (FR-15)
///   InTransit  -> Delivered    proof of delivery recorded at the last Customer stop (FR-20)
///   Delivered  -> Completed    dispatcher closes it; truck becomes Available again (FR-12)
///   Planned or Dispatched -> Cancelled   dispatcher cancels it; a reason is required (FR-12)
///
/// Completed and Cancelled are FINAL: no further change is allowed.
/// In the database the status is stored as text (for example 'Dispatched'),
/// not as a number, so it stays readable in pgAdmin (configured in Infrastructure, Lecture 4).
/// </summary>
public enum TripStatus
{
    Planned,
    Dispatched,
    InTransit,
    Delivered,
    Completed,
    Cancelled
}
