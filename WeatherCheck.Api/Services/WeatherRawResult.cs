namespace WeatherCheck.Api.Models;

public class WeatherRawResult
{
	public double TemperatureC { get; set; }
	public double WindKph { get; set; }
	public string Condition { get; set; } = string.Empty;
	public string Recommendation { get; set; } = string.Empty;
}
