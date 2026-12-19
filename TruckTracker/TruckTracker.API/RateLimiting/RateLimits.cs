using System.Security.Claims;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.RateLimiting;

namespace TruckTracker.API.RateLimiting;

public static class RateLimits
{
    public const string Login = "login";
    public const string PublicTracking = "public-tracking";
    public const string Pings = "pings";

    public static IServiceCollection AddTruckTrackerRateLimits(this IServiceCollection services) =>
        services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

            options.AddPolicy(Login, http => PerMinute(IpOf(http), 5));
            options.AddPolicy(PublicTracking, http => PerMinute(IpOf(http), 30));
            options.AddPolicy(Pings, http =>
                PerMinute(http.User.FindFirstValue(ClaimTypes.NameIdentifier) ?? IpOf(http), 60));

            options.OnRejected = async (context, ct) =>
            {
                if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
                    context.HttpContext.Response.Headers.RetryAfter =
                        ((int)retryAfter.TotalSeconds).ToString();

                await context.HttpContext.Response.WriteAsJsonAsync(new
                {
                    status = 429,
                    title = "Too many requests",
                    detail = "Please wait a moment and try again."
                }, ct);
            };
        });

    private static string IpOf(HttpContext http) =>
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown";

    private static RateLimitPartition<string> PerMinute(string key, int permits) =>
        RateLimitPartition.GetFixedWindowLimiter(key, _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = TimeSpan.FromMinutes(1),
            QueueLimit = 0
        });
}
