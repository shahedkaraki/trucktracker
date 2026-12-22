using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using TruckTracker.Simulator;

var builder = Host.CreateApplicationBuilder(args);


builder.Services.Configure<SimulatorSettings>(
    builder.Configuration.GetSection("Simulator"));


builder.Services.AddHttpClient<TruckTrackerApiClient>((sp, client) =>
{
    var settings = sp.GetRequiredService<IOptions<SimulatorSettings>>().Value;

    client.BaseAddress = new Uri(settings.ApiBaseUrl);
    client.Timeout = TimeSpan.FromSeconds(10);
});


builder.Services.AddTransient<SimulatorRunner>();

using var host = builder.Build();


using var cts = new CancellationTokenSource();

Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cts.Cancel();
};

try
{
    await host.Services
        .GetRequiredService<SimulatorRunner>()
        .RunAsync(cts.Token);
}
catch (Exception ex) when (
    ex is InvalidOperationException
        or HttpRequestException
        or UriFormatException
        or TaskCanceledException
        or ArgumentOutOfRangeException)
{
    Console.WriteLine(ex.Message);

    Environment.ExitCode = 1;
}