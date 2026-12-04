namespace TruckTracker.Core.Entities;

/// <summary>
/// One stop of a trip: the join table between <see cref="Trip"/> and <see cref="Zone"/>
/// (the many-to-many relationship in brief section 4). It plays the same role as
/// Enrollment between Student and Course in Lecture 4, and carries extra fields:
/// the position in the route and the proof of delivery.
///
/// Rules enforced elsewhere:
///  - the pair (TripId, Sequence) is unique, so two stops never share a position (database index);
///  - a Delivery zone must belong to the trip's customer, a Restricted zone can never be a
///    stop, and a trip needs at least one Delivery stop (checked by TripService in FR-10).
/// </summary>
public class TripStop
{
    public int Id { get; set; }

    /// <summary>Foreign key to the trip this stop belongs to.</summary>
    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;

    /// <summary>Foreign key to the zone that is visited at this stop.</summary>
    public int ZoneId { get; set; }
    public Zone Zone { get; set; } = null!;

    /// <summary>Position in the route: 1, 2, 3 ... The truck visits stops in this order.</summary>
    public int Sequence { get; set; }

    /// <summary>
    /// When the truck arrived (UTC). Set automatically by the system when a location
    /// ping falls inside the zone's radius (FR-19). Null until then.
    /// </summary>
    public DateTime? ArrivedAt { get; set; }

    /// <summary>Name of the person who received the goods: proof of delivery (FR-20).</summary>
    public string? ReceiverName { get; set; }

    /// <summary>Path or URL of the proof-of-delivery photo saved for this stop (FR-20).</summary>
    public string? PodPhotoUrl { get; set; }
}
