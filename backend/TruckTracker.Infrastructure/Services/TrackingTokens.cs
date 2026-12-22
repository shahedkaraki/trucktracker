using System.Security.Cryptography;

namespace TruckTracker.Infrastructure.Services;

public static class TrackingTokens
{
    public static string New() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
               .TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
