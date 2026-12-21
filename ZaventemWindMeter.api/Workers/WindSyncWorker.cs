namespace ZaventemWindMeter.api.Workers;

using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using ZaventemWindMeter.api.Data;
using ZaventemWindMeter.api.DTOs;
using ZaventemWindMeter.api.Models;


public class WindSyncWorker : BackgroundService
{
    private readonly IServiceScopeFactory _scopeFactory;  
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WindSyncWorker> _logger;

    private static string BuildOpenMeteoUrl()
    {
        var host = "api." + "open-meteo.com";
        var baseUrl = $"https://{host}/v1/forecast";
        var queryParams = string.Join("&",
            "latitude=50.9010",
            "longitude=4.4844",
            "current=wind_speed_10m,wind_gusts_10m,wind_direction_10m",
            "hourly=wind_speed_10m,wind_gusts_10m,wind_direction_10m",
            "past_days=31",
            "forecast_days=1",
            "wind_speed_unit=kmh",
            "timezone=UTC"
            );

        return $"{baseUrl}?{queryParams}";
    }

    private static readonly string OpenMeteoUrl = BuildOpenMeteoUrl();

    public WindSyncWorker(
        IServiceScopeFactory scopeFactory, IHttpClientFactory httpClientFactory, ILogger<WindSyncWorker> logger)
    {
        _scopeFactory = scopeFactory;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }
        
    protected override async Task ExecuteAsync(CancellationToken stoppingToken) 
    {
        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await SyncWindDataAsync(stoppingToken);
                _logger.LogInformation("Winddata voor Zaventem succesvol gescynchroniseerd.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Fout tijdens het synchroniseren met Open-Meteo");
            }

            await Task.Delay(TimeSpan.FromMinutes(15), stoppingToken);
        }
    }

    private async Task SyncWindDataAsync(CancellationToken ct) 
    {
        var client = _httpClientFactory.CreateClient();
        var response = await client.GetFromJsonAsync<OpenMeteoResponse>(OpenMeteoUrl, ct);
        if (response == null) return;

        using var scope = _scopeFactory.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

        var now = DateTime.UtcNow;
        var cutoffDate = now.AddDays(-31);

        var existingTimestamps = await db.WindReadings
            .Where(w => w.RecordedAt >= cutoffDate)
            .Select(w => w.RecordedAt)
            .ToHashSetAsync(ct);

        var newReadings = new List<WindReading>();

        if (response.Hourly != null)
        {
            for (int i = 0; i < response.Hourly.Time.Count; i++)
            {
                var timestamp = DateTime.SpecifyKind(DateTime.Parse(response.Hourly.Time[i]), DateTimeKind.Utc);

                if (timestamp <= now && timestamp >= cutoffDate && !existingTimestamps.Contains(timestamp))
                {
                    newReadings.Add(new WindReading
                    {
                        RecordedAt = timestamp,
                        WindSpeedKmh = response.Hourly.WindSpeed10m[i] ?? 0,
                        WindGustKmh = response.Hourly.WindGusts10m[i] ?? 0,
                        WindDirectionDegrees = response.Hourly.WindDirection10m[i] ?? 0
                    });
                    existingTimestamps.Add(timestamp);
                }
            }
        }

        if (response.Current != null)
        {
            var currentTimestamp = DateTime.SpecifyKind(DateTime.Parse(response.Current.Time), DateTimeKind.Utc);
            if (!existingTimestamps.Contains(currentTimestamp))
            {
                newReadings.Add(new WindReading
                {
                    RecordedAt = currentTimestamp,
                    WindSpeedKmh = response.Current.WindSpeed10m,
                    WindGustKmh = response.Current.WindGusts10m,
                    WindDirectionDegrees = response.Current.WindDirection10m
                });
            }
        }

        if (newReadings.Count > 0)
        {
            db.WindReadings.AddRange(newReadings);
            await db.SaveChangesAsync(ct);
        }

        await db.WindReadings
            .Where(w => w.RecordedAt < cutoffDate)
            .ExecuteDeleteAsync(ct);
    }
}

