namespace WeatherCheck.Api.Models;

public class WeatherResultDto
{
	public double TemperatureC { get; set; }
	public double WindKph { get; set; }
	public string Condition { get; set; } = string.Empty; // Sunny, Windy, Rainy, Snowing
	public string Recommendation { get; set; } = string.Empty;
}
