using WebApplication1.Models;

namespace WebApplication1.Services
{
    public interface IWeatherService
    {
        Task<WeatherResponse> GetWeatherJsonAsync(string cityName);
        Task<SimpleWeatherXmlResponse> GetWeatherXmlAsync(string cityName);
    }
}
