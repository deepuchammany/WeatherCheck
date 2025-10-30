using System.Text.Json;
using WeatherCheck.Api.Models;

namespace WeatherCheck.Api.Services;

/// <summary>
/// Concrete implementation that calls the OpenWeather API using IHttpClientFactory.
/// Responsible for parsing the JSON payload, applying unit conversions, mapping
/// to a simplified condition value, and producing a small recommendation string.
/// </summary>
public class OpenWeatherService : IOpenWeatherService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;
    private readonly ILogger<OpenWeatherService> _logger;

    public OpenWeatherService(IHttpClientFactory httpClientFactory, IConfiguration config, ILogger<OpenWeatherService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
        _logger = logger;
    }

    /// <summary>
    /// Fetches current weather for a coordinate pair from the OpenWeather API.
    /// - Requires OPENWEATHER_API_KEY in configuration.
    /// - Converts temperature to Celsius (units=metric) and wind speed from m/s to km/h.
    /// - Maps upstream weather "main" values to a simplified set: Sunny, Rainy, Snowing, Windy.
    /// - Produces a short recommendation string according to business rules.
    /// </summary>
    public async Task<WeatherRawResult> GetCurrentWeatherAsync(double lat, double lon, CancellationToken ct = default)
    {
        var apiKey = _config["OpenWeatherApiKey"];
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new InvalidOperationException("OpenWeatherApiKey not configured.");

        var client = _httpClientFactory.CreateClient("OpenWeather");

        // units=metric returns temps in Celsius, wind in m/s
        var url = $"data/2.5/weather?lat={lat}&lon={lon}&units=metric&appid={apiKey}";

        // Perform the HTTP request and ensure success status
        using var resp = await client.GetAsync(url, ct);
        resp.EnsureSuccessStatusCode();

        using var stream = await resp.Content.ReadAsStreamAsync(ct);

        // Parse JSON using System.Text.Json
        var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

        // parse temperature (Celsius)
        var temp = doc.RootElement.GetProperty("main").GetProperty("temp").GetDouble();

        // parse wind speed in m/s and convert to km/h (1 m/s = 3.6 km/h)
        var windMs = doc.RootElement.GetProperty("wind").GetProperty("speed").GetDouble();
        var windKph = windMs * 3.6;

        // parse weather main and description (first array element)
        var weatherMain = doc.RootElement.GetProperty("weather")[0].GetProperty("main").GetString() ?? string.Empty;
        var weatherDesc = doc.RootElement.GetProperty("weather")[0].GetProperty("description").GetString() ?? string.Empty;

        // Map to simple conditions
        var condition = MapToSimpleCondition(weatherMain, windKph);

        // Build recommendation according to rules:
        // - If >25°C -> "It’s a great day for a swim".
        // - On a sunny day -> "Don't forget to bring a hat".
        // - If <15°C and (raining or snowing) -> "Don't forget to bring a coat".
        // - If raining -> "Don’t forget the umbrella".
        // Priority:
        // 1) temp > 25 => swim
        // 2) temp < 15 && (Rainy or Snowing) => coat
        // 3) Rainy => umbrella
        // 4) Sunny => hat
        string recommendation;
        if (temp > 25) recommendation = "It’s a great day for a swim";
        else if (temp < 15 && (condition == "Rainy" || condition == "Snowing")) recommendation = "Don't forget to bring a coat";
        else if (condition == "Rainy") recommendation = "Don’t forget the umbrella";
        else if (condition == "Sunny") recommendation = "Don't forget to bring a hat";
        else recommendation = "Dress comfortably";

        return new WeatherRawResult
        {
            TemperatureC = temp,
            WindKph = windKph,
            Condition = condition,
            Recommendation = recommendation
        };
    }

    /// <summary>
    /// Simplifies upstream weather "main" values into a small set of condition names.
    /// Also treats sufficiently strong wind as "Windy".
    /// </summary>
    private string MapToSimpleCondition(string weatherMain, double windKph)
    {
        var wm = weatherMain.ToLowerInvariant();
        if (wm.Contains("clear")) return "Sunny";
        if (wm.Contains("rain") || wm.Contains("drizzle") || wm.Contains("thunderstorm")) return "Rainy";
        if (wm.Contains("snow")) return "Snowing";

        // Windy if wind is strong (threshold: 36 km/h ~ 10 m/s)
        if (windKph >= 36) return "Windy";

        // fallback to Sunny for clouds? choose Sunny as neutral
        if (wm.Contains("cloud")) return "Sunny";

        return "Sunny";
    }
}
