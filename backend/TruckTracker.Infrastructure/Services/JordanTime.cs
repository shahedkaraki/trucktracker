namespace TruckTracker.Infrastructure.Services;

internal static class JordanTime
{
    private static readonly TimeZoneInfo Zone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Amman");

    public static DateTime From(DateTime utc) => TimeZoneInfo.ConvertTimeFromUtc(utc, Zone);
}
