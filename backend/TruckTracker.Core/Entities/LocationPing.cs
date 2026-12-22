namespace TruckTracker.Core.Entities;
    public class LocationPing
    {
       public int Id { get; set; }
       public int TripId { get; set; }
       public Trip Trip { get; set; } = null!;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public double SpeedKmh { get; set; }
      public DateTime RecordedAt { get; set; }
    }