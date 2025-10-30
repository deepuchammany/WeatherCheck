using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Moq;
using System.Threading;
using System.Threading.Tasks;
using WeatherCheck.Api.Controllers;
using WeatherCheck.Api.Models;
using WeatherCheck.Api.Services;
using Xunit;

namespace WeatherCheck.Tests
{
    /// <summary>
    /// Unit tests for <see cref="WeatherController"/>.
    /// 
    /// These tests verify:
    /// - Validation behavior when required parameters are missing.
    /// - Mapping from raw weather data to DTO and preserving recommendation/condition.
    /// - Recommendation logic for warm temperatures.
    /// - Rate-limiting behavior implemented by <see cref="RequestCounter"/> (every 5th request returns 503).
    /// </summary>
    public class WeatherControllerTests
    {
        /// <summary>
        /// Scenario: Caller omits required latitude/longitude parameters.
        /// Arrange: Create controller with a mocked weather service and a fresh RequestCounter.
        /// Act: Call Get with null lat/lon.
        /// Assert: Controller should return BadRequestObjectResult.
        /// </summary>
        [Fact]
        public async Task Get_Returns_BadRequest_When_MissingParams()
        {
            var mock = new Mock<IOpenWeatherService>();
            var counter = new RequestCounter();
            // Create controller under test. Use a NullLogger to avoid logging infrastructure.
            var controller = new WeatherController(mock.Object, counter, new Microsoft.Extensions.Logging.Abstractions.NullLogger<WeatherController>());

            // Act: Missing parameters should trigger validation failure.
            var result = await controller.Get(null, null, CancellationToken.None);

            // Assert: Expect a BadRequestObjectResult when inputs are invalid.
            result.Should().BeOfType<BadRequestObjectResult>();
        }

        /// <summary>
        /// Scenario: External weather service returns a "Sunny" condition and a hat recommendation.
        /// Arrange: Mock IOpenWeatherService to return specific WeatherRawResult.
        /// Act: Call Get with valid coordinates.
        /// Assert: Result is OkObjectResult and DTO contains expected condition and recommendation.
        /// </summary>
        [Fact]
        public async Task Get_Returns_Sunny_And_HatRecommendation()
        {
            var mock = new Mock<IOpenWeatherService>();
            // Mock returns an easily asserted WeatherRawResult
            mock.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WeatherRawResult
                {
                    TemperatureC = 20,
                    WindKph = 5,
                    Condition = "Sunny",
                    Recommendation = "Don't forget to bring a hat"
                });

            var counter = new RequestCounter();
            var controller = new WeatherController(mock.Object, counter, new Microsoft.Extensions.Logging.Abstractions.NullLogger<WeatherController>());

            // Act: Call controller with valid coordinates
            var result = await controller.Get(-41.28, 174.78, CancellationToken.None) as OkObjectResult;

            // Assert: Response should be OK and DTO properties should match the mock data
            result.Should().NotBeNull();
            var dto = result!.Value as WeatherResultDto;
            dto!.Condition.Should().Be("Sunny");
            dto.Recommendation.Should().Be("Don't forget to bring a hat");
        }

        /// <summary>
        /// Scenario: Temperature over 25°C should produce a swim recommendation.
        /// Arrange: Mock weather service to return TemperatureC = 27 and a swim recommendation text.
        /// Act: Call Get and inspect recommendation text.
        /// Assert: Recommendation should start with the swim suggestion.
        /// </summary>
        [Fact]
        public async Task Get_Returns_Swim_When_Over25()
        {
            var mock = new Mock<IOpenWeatherService>();
            // Provide warm temperature and an appropriate recommendation string
            mock.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WeatherRawResult
                {
                    TemperatureC = 27,
                    WindKph = 5,
                    Condition = "Sunny",
                    Recommendation = "It’s a great day for a swim"
                });

            var counter = new RequestCounter();
            var controller = new WeatherController(mock.Object, counter, new Microsoft.Extensions.Logging.Abstractions.NullLogger<WeatherController>());

            // Act: Invoke controller and extract DTO
            var result = await controller.Get(-41.28, 174.78, CancellationToken.None) as OkObjectResult;
            var dto = result!.Value as WeatherResultDto;

            // Assert: Recommendation begins with the expected swim message
            dto!.Recommendation.Should().StartWith("It’s a great day for a swim");
        }

        /// <summary>
        /// Scenario: The RequestCounter should cause every 5th request to be rejected with a 503 Service Unavailable.
        /// Arrange: Mock weather service returns a normal rainy result; create a new RequestCounter.
        /// Act: Call controller Get 4 times (should be OK), then call a 5th time (should return 503).
        /// Assert: First 4 responses are OkObjectResult; the 5th is an ObjectResult with StatusCode 503.
        /// </summary>
        [Fact]
        public async Task Every5thRequest_Returns_503()
        {
            var mock = new Mock<IOpenWeatherService>();
            // Normal response for non-rate-limited calls
            mock.Setup(s => s.GetCurrentWeatherAsync(It.IsAny<double>(), It.IsAny<double>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new WeatherRawResult
                {
                    TemperatureC = 10,
                    WindKph = 5,
                    Condition = "Rainy",
                    Recommendation = "Don’t forget the umbrella"
                });

            var counter = new RequestCounter();
            var controller = new WeatherController(mock.Object, counter, new Microsoft.Extensions.Logging.Abstractions.NullLogger<WeatherController>());

            // Act & Assert: First 4 calls -> OK
            for (int i = 0; i < 4; i++)
            {
                var r = await controller.Get(-41.28, 174.78, CancellationToken.None);
                r.Should().BeOfType<OkObjectResult>();
            }

            // 5th call -> should be rate-limited and return 503
            var fifth = await controller.Get(-41.28, 174.78, CancellationToken.None);
            fifth.Should().BeAssignableTo<ObjectResult>();
            ((ObjectResult)fifth).StatusCode.Should().Be(503);
        }
    }
}
