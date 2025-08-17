using Microsoft.AspNetCore.Mvc;
using WebApplication1.Services;
using WebApplication1.Utils;
using WebApplication1.Models;

namespace WebApplication1.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class WeatherController : ApiResponse
    {
        private readonly IWeatherService _weatherService;
        private readonly ILogger<WeatherController> _logger;

        public WeatherController(
            IHttpContextAccessor httpContextAccessor,
            IWeatherService weatherService,
            ILogger<WeatherController> logger) : base(httpContextAccessor)
        {
            _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        /// <summary>
        /// Get weather information for a city in JSON format
        /// </summary>
        /// <param name="cityName">Name of the city</param>
        /// <returns>Weather information in JSON format</returns>
        [HttpGet("json/{cityName}")]
        public async Task<IActionResult> GetWeatherJson(string cityName)
        {
            try
            {
                _logger.LogInformation("Requesting weather data in JSON format for city: {CityName}", cityName);
                
                var weatherData = await _weatherService.GetWeatherJsonAsync(cityName);
                
                return Success(
                    statusCode: 200,
                    message: $"Weather data retrieved successfully for {cityName}",
                    data: weatherData
                );
            }
            catch (ApiException apiEx)
            {
                _logger.LogWarning("API exception occurred for city {CityName}: {Message}", cityName, apiEx.Message);
                return Error(apiEx.StatusCode, apiEx, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while fetching weather data for city: {CityName}", cityName);
                return Error(500, ex, true);
            }
        }

        /// <summary>
        /// Get weather information for a city in XML format
        /// </summary>
        /// <param name="cityName">Name of the city</param>
        /// <returns>Weather information in XML format</returns>
        [HttpGet("xml/{cityName}")]
        public async Task<IActionResult> GetWeatherXml(string cityName)
        {
            try
            {
                _logger.LogInformation("Requesting weather data in XML format for city: {CityName}", cityName);
                
                var weatherData = await _weatherService.GetWeatherXmlAsync(cityName);
                
                return Success(
                    statusCode: 200,
                    message: $"Weather data retrieved successfully for {cityName}",
                    data: weatherData
                );
            }
            catch (ApiException apiEx)
            {
                _logger.LogWarning("API exception occurred for city {CityName}: {Message}", cityName, apiEx.Message);
                return Error(apiEx.StatusCode, apiEx, true);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error occurred while fetching weather data for city: {CityName}", cityName);
                return Error(500, ex, true);
            }
        }



        /// <summary>
        /// Health check endpoint
        /// </summary>
        /// <returns>Service health status</returns>
        [HttpGet("health")]
        public IActionResult Health()
        {
            return Success(
                statusCode: 200,
                message: "Weather API service is healthy",
                data: new { Status = "Healthy", Timestamp = DateTime.UtcNow }
            );
        }
    }
}
