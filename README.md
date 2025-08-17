# Weather API Application

## Overview
This is an ASP.NET Core Web API application that integrates with the OpenWeatherMap API to provide weather information for cities in both JSON and XML formats.

## Features
- **JSON Weather Endpoint**: `/api/weather/json/{cityName}` - Returns weather data in JSON format
- **XML Weather Endpoint**: `/api/weather/xml/{cityName}` - Returns weather data in XML format
- **Health Check**: `/api/weather/health` - Service health status
- **Comprehensive Logging**: Using Serilog with file and console output
- **Error Handling**: Proper exception handling with detailed error responses
- **Input Validation**: City name validation and format checking

## Architecture

### SOLID Principles Implementation
- **Single Responsibility**: Each class has one clear purpose
- **Open/Closed**: Services are extensible through interfaces
- **Liskov Substitution**: Services can be easily swapped
- **Interface Segregation**: Clean, focused interfaces
- **Dependency Inversion**: Dependencies injected through constructor

### Code Quality Features
- **Readability over Cleverness**: Clear, maintainable code
- **DRY Principle**: Common functionality extracted to base classes
- **Fail-Fast Validation**: Input validation with clear error messages
- **Comprehensive Logging**: Structured logging with Serilog
- **Exception Handling**: Proper error handling and logging

## Project Structure

```
WebApplication1/
├── Controllers/
│   └── WeatherController.cs          # Main API controller
├── Models/
│   ├── WeatherModels.cs              # JSON response models
│   ├── WeatherXmlModels.cs           # XML response models
│   └── SimpleWeatherXml.cs           # Simplified XML models
├── Services/
│   ├── IWeatherService.cs            # Weather service interface
│   └── WeatherService.cs             # Weather service implementation
├── Utils/
│   └── ApiResponse.cs                # Common API response utility
├── Program.cs                         # Application entry point
└── appsettings.json                  # Configuration file
```

## Setup Instructions

### 1. Get OpenWeatherMap API Key
1. Visit [OpenWeatherMap](https://openweathermap.org/)
2. Create a free account
3. Get your API key from the dashboard

### 2. Configure API Key
Update in `appsettings.json`:
```json
{
  "OpenWeatherMap": {
    "ApiKey": "ApiKey",
    "BaseUrl": "https://api.openweathermap.org/data/2.5/weather"
  }
}
```

### 3. Run the Application
```bash
dotnet restore
dotnet build
dotnet run
```

This application will start on:
- HTTP: http://localhost:5237
- HTTPS: https://localhost:7246



## Response Format

### Success Response
```json
{
  "statusCode": 200,
  "message": "Weather data retrieved successfully for London",
  "data": {
    // Weather data from OpenWeatherMap API
  }
}
```

### Error Response
```json
{
  "statusCode": 400,
  "error": "City name cannot be null or empty",
  "details": "Additional error details"
}
```

## Logging

This application uses Serilog for comprehensive logging:
- **Console Output**: Real-time logging during development
- **File Output**: Daily rolling log files in `logs/` directory
- **Log Levels**: Debug, Information, Warning, Error
- **Structured Logging**: JSON-formatted log entries

## Error Handling

- **Input Validation**: City name validation (non-empty, max 100 characters)
- **HTTP Error Handling**: Proper handling of API errors (404, 401, 429, etc.)
- **Exception Logging**: Detailed error logging with stack traces
- **User-Friendly Messages**: Clear error messages for API consumers

## Dependencies

- **ASP.NET Core 8.0**: Web framework
- **Serilog**: Structured logging
- **System.Xml.XmlSerializer**: XML handling
- **System.Text.Json**: JSON handling
- **Microsoft.Extensions.Http**: HTTP client factory

## Testing

### Manual Testing
1. Start the application
2. Test health endpoint: `GET /api/weather/health`
3. Test JSON endpoint: `GET /api/weather/json/London`
4. Test XML endpoint: `GET /api/weather/xml/London`

### Expected Behavior
- **Health Endpoint**: Should return 200 OK
- **JSON Endpoint**: Should return weather data in JSON format
- **XML Endpoint**: Should return weather data in XML format
- **Invalid City**: Should return appropriate error message
- **Invalid API Key**: Should return 401 Unauthorized

## Troubleshooting

### Common Issues
1. **API Key Not Configured**: Ensure `appsettings.json` has valid/invalid API key
2. **City Not Found**: Verify city name spelling and try different cities
3. **XML Parsing Errors**: Check if OpenWeatherMap XML format has changed
4. **Port Already in Use**: Change port in `launchSettings.json` or stop conflicting processes
5. **API rate limit exceede**: The client has sent too many requests in a given timeframe.
### Logs
Check the `logs/` directory for detailed error information and API request/response logs.

## Future Enhancements

- **Caching**: Implement response caching for better performance
- **Rate Limiting**: Add API rate limiting to prevent abuse
- **Authentication**: Add API key authentication for consumers
- **Metrics**: Add performance metrics and monitoring
- **Unit Tests**: Comprehensive unit test coverage
- **Integration Tests**: End-to-end API testing

## License

This project is for educational purposes and demonstrates best practices for building ASP.NET Core Web APIs.

