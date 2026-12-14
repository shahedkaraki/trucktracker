namespace TruckTracker.Core.DTOs.Pings
{
    public class PingsDtos
    {
        public record CreatePingDto(double Latitude, double Longitude,double SpeedKmh, DateTime ?RecordedAt=null);
        // "string?" means the value may be null. "= null" is the default value
        public record PingResponseDto(int Id, int TripId, double Latitude, double Longitude, double SpeedKmh, DateTime RecordedAt);


    }
}
