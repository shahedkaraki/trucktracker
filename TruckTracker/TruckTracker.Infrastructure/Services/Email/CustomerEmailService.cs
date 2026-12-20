using System.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using TruckTracker.Core.Entities;
using TruckTracker.Core.Interfaces;
using TruckTracker.Core.Settings;

namespace TruckTracker.Infrastructure.Services.Email;

public class CustomerEmailService(
    IEmailSender email,
    IOptions<FrontendSettings> frontend,
    ILogger<CustomerEmailService> logger) : ICustomerEmailService
{
    public Task TripStartedAsync(Trip trip)
    {
        var link = $"{frontend.Value.BaseUrl.TrimEnd('/')}/track/{trip.TrackingToken}";
        var body = $"""
            <p>Hello {Html(trip.CustomerName)},</p>
            <p>Your delivery <b>{Html(trip.Reference)}</b> is on the way.
               Expected arrival: {trip.ExpectedArrival:dd MMM yyyy, HH:mm} (UTC).</p>
            <p><a href="{link}">Track your delivery</a></p>
            <p>TruckTrack</p>
            """;
        return SendSafelyAsync(trip, $"Your delivery {trip.Reference} is on the way", body);
    }

    public Task TripDeliveredAsync(Trip trip)
    {
        var body = $"""
            <p>Hello {Html(trip.CustomerName)},</p>
            <p>Your delivery <b>{Html(trip.Reference)}</b> was delivered
               on {trip.DeliveredAt:dd MMM yyyy, HH:mm} (UTC). Thank you.</p>
            <p>TruckTrack</p>
            """;
        return SendSafelyAsync(trip, $"Your delivery {trip.Reference} was delivered", body);
    }

    // An email problem must never break the trip (Concept 4, rule 1).
    private async Task SendSafelyAsync(Trip trip, string subject, string body)
    {
        if (string.IsNullOrWhiteSpace(trip.CustomerEmail)) return;
        try
        {
            await email.SendAsync(trip.CustomerEmail, trip.CustomerName, subject, body);
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Email '{Subject}' for trip {Reference} failed.", subject,
                trip.Reference);
        }
    }

    private static string Html(string text) => WebUtility.HtmlEncode(text);
}