
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace TruckTracker.Simulator;


public record LoginResult(
    string Token,
    DateTime ExpiresAt,
    string FullName,
    string Role);


public class TruckTrackerApiClient(HttpClient http)
{

    public async Task<LoginResult> LoginAsync(
        string email,
        string password,
        CancellationToken ct)
    {
        using var response = await http.PostAsJsonAsync(
            "api/auth/login",
            new { email, password },
            ct);

        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException(
                $"Login failed: {(int)response.StatusCode} " +
                await response.Content.ReadAsStringAsync(ct));
        }

        var login = await response.Content.ReadFromJsonAsync<LoginResult>(ct)
            ?? throw new InvalidOperationException(
                "Login returned an empty body.");

        http.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login.Token);

        return login;
    }

    public Task<HttpResponseMessage> StartTripAsync(
    int tripId,
    CancellationToken ct)
    {
        return http.PostAsync(
            $"api/driver/trips/{tripId}/start",
            content: null,
            ct);
    }

    public Task<HttpResponseMessage> SendPingAsync(
    int tripId,
    RoutePoint point,
    CancellationToken ct)
    {
        return http.PostAsJsonAsync(
            $"api/driver/trips/{tripId}/pings",
            new
            {
                latitude = point.Latitude,
                longitude = point.Longitude,
                speedKmh = point.SpeedKmh
            },
            ct);
    }
}
