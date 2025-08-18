## Setup

### 1. Get OpenWeatherMap API Key
1. Create a free account at [OpenWeatherMap](https://openweathermap.org/)  
2. Retrieve your API key from the dashboard  

### 2. Configure API Key
Update `appsettings.json`:
```json
{
  "OpenWeatherMap": {
    "ApiKey": "YOUR_API_KEY",
    "BaseUrl": "https://api.openweathermap.org/data/2.5/weather"
  }
}
```
### 3. Run the Application:


```json
dotnet restore

dotnet build

dotnet run
```

## The application will be available at:

HTTP → http://localhost:5237/swagger/index.html

HTTPS → https://localhost:7246/swagger/index.html

### 4. Manual Tests

GET /api/weather/health → 200 OK

GET /api/weather/json/London → JSON weather data

GET /api/weather/xml/London → XML weather data

Invalid city → returns error message

Invalid API key → returns 401 Unauthorized
