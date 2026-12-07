using System.Security.Cryptography;

namespace TruckTracker.Infrastructure.Services;

/// <summary>
/// Creates the random token used in a trip's public tracking link (FR-23, brief section 4:
/// "TrackingToken is unique and random, not the trip Id, so nobody can guess another
/// customer's link").
/// </summary>
public static class TrackingTokens
{
    /// <summary>
    /// 32 random bytes from the operating system's cryptographic generator, written as
    /// URL-safe Base64: '+' becomes '-', '/' becomes '_' and the '=' padding is removed.
    /// The result is 43 characters and can be used directly in a URL.
    /// (Random.Shared would NOT be safe here: its output can be predicted.)
    /// </summary>
    public static string New() =>
        Convert.ToBase64String(RandomNumberGenerator.GetBytes(32))
               .TrimEnd('=').Replace('+', '-').Replace('/', '_');
}
