namespace TruckTracker.Core.Entities;

public class TripStop
{
    public int Id { get; set; }

    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;

    public int ZoneId { get; set; }
    public Zone Zone { get; set; } = null!;

    public int Sequence { get; set; }

    public DateTime? ArrivedAt { get; set; }

    public string? ReceiverName { get; set; }

    public string? PodPhotoUrl { get; set; }
}
