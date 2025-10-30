using Microsoft.AspNetCore.Mvc;
using WeatherCheck.Api.Models;
using WeatherCheck.Api.Services;

namespace WeatherCheck.Api.Controllers;

/// <summary>
/// API controller that exposes a single endpoint to get current weather
/// for a latitude/longitude coordinate. Uses an injected <see cref="IOpenWeatherService"/>
/// to fetch and translate upstream provider data into a simple DTO.
/// </summary>
[ApiController]
[Route("[controller]")]
public class WeatherController : ControllerBase
{
    private readonly IOpenWeatherService _openWeather;
    private readonly RequestCounter _counter;
    private readonly ILogger<WeatherController> _logger;

    /// <summary>
    /// Controller constructor. Dependencies are injected by the DI container.
    /// </summary>
    public WeatherController(IOpenWeatherService openWeather, RequestCounter counter, ILogger<WeatherController> logger)
    {
        _openWeather = openWeather;
        _counter = counter;
        _logger = logger;
    }

    /// <summary>
    /// GET /weather?lat={lat}&amp;lon={lon}
    /// Returns a simplified weather DTO for the provided coordinates.
    /// </summary>
    /// <param name="lat">Latitude (required)</param>
    /// <param name="lon">Longitude (required)</param>
    /// <param name="ct">Cancellation token propagated to upstream HTTP calls</param>
    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] double? lat, [FromQuery] double? lon, CancellationToken ct)
    {
        // Validate required query parameters
        if (!lat.HasValue || !lon.HasValue)
            return BadRequest(new { message = "Please provide lat and lon query parameters." });

        // Simple request counter used for simulating upstream failures in tests/dev
        var requestNumber = _counter.Increment();

        // Simulate occasional upstream failure: every 5th request returns 503
        // This is intentional test behavior and logged for visibility.
        if (requestNumber % 5 == 0)
        {
            _logger.LogWarning("Simulated upstream failure on request {RequestNumber}", requestNumber);
            return StatusCode(StatusCodes.Status503ServiceUnavailable, new { message = "Service temporarily unavailable. Try again." });
        }

        try
        {
            // Fetch raw weather from the service which calls the upstream API
            var raw = await _openWeather.GetCurrentWeatherAsync(lat.Value, lon.Value, ct);

            // Map upstream data to a stable DTO returned by this API
            var dto = new WeatherResultDto
            {
                TemperatureC = Math.Round(raw.TemperatureC, 1),
                WindKph = Math.Round(raw.WindKph, 1),
                Condition = raw.Condition,
                Recommendation = raw.Recommendation
            };

            return Ok(dto);
        }
        catch (HttpRequestException ex)
        {
            // Upstream network or non-success status; return 502 Bad Gateway
            _logger.LogError(ex, "Upstream error while fetching weather");
            return StatusCode(StatusCodes.Status502BadGateway, new { message = "Upstream weather provider error." });
        }
        catch (OperationCanceledException)
        {
            // Client disconnected / request cancelled. 499 (Client Closed Request) used optionally.
            return StatusCode(StatusCodes.Status499ClientClosedRequest);
        }
        catch (Exception ex)
        {
            // Unexpected errors are logged and surfaced as generic 500 responses.
            _logger.LogError(ex, "Unexpected error");
            return StatusCode(500, new { message = "Unexpected server error." });
        }
    }
}
