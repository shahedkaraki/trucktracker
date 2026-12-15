namespace TruckTracker.Core.Interfaces;

/// <summary>
/// Builds downloadable trip reports in Excel or PDF format for a given date range.
/// </summary>
public interface ITripReportService
{
    /// <summary>
    /// Generates report file bytes, content type, and file name for the requested range and format.
    /// </summary>
    Task<(byte[] Content, string ContentType, string FileName)> BuildAsync(
        DateTime? from, DateTime? to, string format);
}