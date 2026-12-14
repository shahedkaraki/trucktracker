
namespace TruckTracker.Core.DTOs.Pings;
    
        public record CreatePingDto(double Latitude, double Longitude,double SpeedKmh, DateTime ?RecordedAt=null);
        public record PingResponseDto(int Id, int TripId, double Latitude, double Longitude, double SpeedKmh, DateTime RecordedAt);
