using System.Text.Json;
using System.Xml.Serialization;
using WebApplication1.Models;
using WebApplication1.Utils;

namespace WebApplication1.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<WeatherService> _logger;
        private readonly IConfiguration _configuration;
        private readonly string _apiKey;
        private readonly string _baseUrl;

        public WeatherService(
            HttpClient httpClient,
            ILogger<WeatherService> logger,
            IConfiguration configuration)
        {
            _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _configuration = configuration ?? throw new ArgumentNullException(nameof(configuration));
            
            _apiKey = _configuration["OpenWeatherMap:ApiKey"] 
                ?? throw new InvalidOperationException("OpenWeatherMap API key not configured");
            _baseUrl = _configuration["OpenWeatherMap:BaseUrl"] 
                ?? "https://api.openweathermap.org/data/2.5/weather";
        }



        public async Task<WeatherResponse> GetWeatherJsonAsync(string cityName)
        {
            try
            {
                ValidateCityName(cityName);

                var url = $"{_baseUrl}?q={Uri.EscapeDataString(cityName)}&appid={_apiKey}&units=metric";
                _logger.LogDebug("Making HTTP request to: {Url}", url);

                var response = await _httpClient.GetAsync(url);
                await ValidateHttpResponseAsync(response, cityName);

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("Received JSON response: {Content}", content);

                var weatherResponse = JsonSerializer.Deserialize<WeatherResponse>(content, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (weatherResponse == null)
                {
                    throw new InvalidOperationException("Failed to deserialize JSON response");
                }

                _logger.LogInformation("Successfully retrieved weather data for city: {CityName}", cityName);
                return weatherResponse;
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error fetching JSON weather data for city: {CityName}", cityName);
                throw;
            }
        }

        public async Task<SimpleWeatherXmlResponse> GetWeatherXmlAsync(string cityName)
        {
            try
            {
                ValidateCityName(cityName);

                var url = $"{_baseUrl}?q={Uri.EscapeDataString(cityName)}&mode=xml&appid={_apiKey}&units=metric";
                _logger.LogDebug("Making HTTP request to: {Url}", url);

                var response = await _httpClient.GetAsync(url);
                await ValidateHttpResponseAsync(response, cityName);

                var content = await response.Content.ReadAsStringAsync();
                _logger.LogDebug("Received XML response: {Content}", content);

                try
                {
                    var serializer = new XmlSerializer(typeof(SimpleWeatherXmlResponse));
                    using var reader = new StringReader(content);
                    
                    var weatherResponse = serializer.Deserialize(reader) as SimpleWeatherXmlResponse;
                    
                    if (weatherResponse == null)
                    {
                        throw new InvalidOperationException("Failed to deserialize XML response");
                    }

                    _logger.LogInformation("Successfully retrieved XML weather data for city: {CityName}", cityName);
                    return weatherResponse;
                }
                catch (Exception xmlEx)
                {
                    _logger.LogError(xmlEx, "XML deserialization failed for city {CityName}. Content: {Content}", cityName, content);
                    throw new InvalidOperationException($"Failed to parse XML response: {xmlEx.Message}");
                }
            }
            catch (Exception e)
            {
                _logger.LogError(e, "Error fetching XML weather data for city: {CityName}", cityName);
                throw;
            }
        }

        private static void ValidateCityName(string cityName)
        {
            if (string.IsNullOrWhiteSpace(cityName))
            {
                throw new ArgumentException("City name cannot be null or empty", nameof(cityName));
            }

            if (cityName.Length > 100)
            {
                throw new ArgumentException("City name is too long (maximum 100 characters)", nameof(cityName));
            }
        }



        private async Task ValidateHttpResponseAsync(HttpResponseMessage response, string cityName)
        {
            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync();
                _logger.LogError("HTTP request failed for city {CityName}. Status: {StatusCode}, Content: {Content}", 
                    cityName, response.StatusCode, errorContent);

                var errorMessage = response.StatusCode switch
                {
                    System.Net.HttpStatusCode.NotFound => $"City '{cityName}' not found",
                    System.Net.HttpStatusCode.Unauthorized => "Invalid API key",
                    System.Net.HttpStatusCode.TooManyRequests => "API rate limit exceeded",
                    _ => $"HTTP request failed with status {response.StatusCode}"
                };

                throw new ApiException(errorMessage, (int)response.StatusCode);
            }
        }
    }
}
