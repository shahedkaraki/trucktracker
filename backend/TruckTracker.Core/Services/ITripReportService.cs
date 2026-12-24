namespace TruckTracker.Core.Services;

public interface ITripReportService
{
    Task<(byte[] Content, string ContentType, string FileName)> BuildAsync(
        DateTime? from, DateTime? to, string format);
}