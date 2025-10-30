using WeatherCheck.Api.Models;

namespace WeatherCheck.Api.Services;

public interface IOpenWeatherService
{
    Task<WeatherRawResult> GetCurrentWeatherAsync(double lat, double lon, CancellationToken ct = default);
}
