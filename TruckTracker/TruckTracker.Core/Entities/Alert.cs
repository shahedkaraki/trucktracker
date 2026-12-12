using System;
using System.Collections.Generic;
using System.Text;
using TruckTracker.Core.Enums;

namespace TruckTracker.Core.Entities;

public class Alert
{
    public int Id { get; set; }
    public int TripId { get; set; }
    public Trip Trip { get; set; } = null!;
    public AlertType Type { get; set; }
    public string Message { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
    public AlertStatus Status { get; set; } = AlertStatus.Open;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? HandledById { get; set; }
    public User? HandledBy { get; set; }
    public DateTime? HandledAt { get; set; }     
    public string? ResolutionNote { get; set; }  // required to resolve (FR-22)
}
