## 🌐 Async Weather Aggregator
### Goal

Simulate a weather aggregator API that fetches data from multiple async endpoints and returns the average temperature.

### Description

This project demonstrates a minimal but production-ready ASP.NET Core Web API that:

Calls multiple fake weather sources asynchronously.

Aggregates the results.

Returns the average temperature along with individual source data.

Supports parallel execution, cancellation, and error handling.

### Features

- Controller-based API (WeatherController)

- Service abstraction (IWeatherService / WeatherService)

- Parallel async calls using Task.WhenAll()

- Cancellation support via CancellationToken

- Error handling for failed sources

- Swagger/OpenAPI documentation with example responses

- Unit and integration tests

### Example Response
```json
{
  "sources": {
    "SourceA": 22.3,
    "SourceB": 21.9,
    "SourceC": 23.1
  },
  "average": 22.4
}
```

### Getting Started
#### Requirements

- .NET 6+ / 7 / 8 / 9 SDK

- Visual Studio, VS Code, or dotnet CLI

#### Running the API

1. Restore packages:
```
dotnet restore
```

2. Run the API:

dotnet run --project WeatherAggregator


3. Open Swagger UI in your browser:

HTTPS: https://localhost:5001/swagger/index.html
HTTP:  http://localhost:5000/swagger/index.html


4. Test the endpoint /api/weather.

### Project Structure
```
WeatherAggregator/
 ├── Program.cs                # Main entry point
 ├── Controllers/
 │    └── WeatherController.cs
 ├── Services/
 │    ├── IWeatherService.cs
 │    └── WeatherService.cs
 └── Models/
      └── WeatherResult.cs

WeatherAggregator.Tests/
 ├── WeatherServiceTests.cs
 └── WeatherControllerTests.cs
```

### Testing

Run unit and integration tests:
```
dotnet test
```

- Service tests verify aggregation, random source simulation, and cancellation behavior.

- Controller tests verify the API endpoint and JSON response.

### Implementation Notes

- Parallel async calls: All weather sources are called in parallel using Task.WhenAll() for efficiency.

- Cancellation: Calls respect CancellationToken, and the service throws OperationCanceledException if canceled.

- Error handling: Failed sources are ignored, but the API continues to return results from successful sources.

- Swagger: Interactive documentation with example JSON and response codes.

### Getting Production Ready

If you want to deploy this API in a real environment:

1. Environment Variables

- Use ASPNETCORE_ENVIRONMENT to set Development, Staging, or Production.

- Configure ports and URLs via launchSettings.json or builder.WebHost.UseUrls(...).

2. HTTPS

- Production must use a valid SSL certificate.

- Configure Kestrel or reverse proxy (e.g., Nginx, IIS) for HTTPS termination.

3. Configuration

- Use appsettings.json and appsettings.{Environment}.json for environment-specific settings.

- Store secrets and API keys in environment variables or secure vaults.

4. Logging

- Use ILogger<T> throughout services and controllers.

- Configure logging providers (Console, File, Application Insights, etc.) for production monitoring.

5. Health Checks & Monitoring

- Consider adding /health endpoint for uptime checks.

- Monitor exceptions and API latency with metrics.

6. Deployment

- Publish with:
```
dotnet publish -c Release -o ./publish
```

- Deploy to your hosting platform (Azure, AWS, Docker, etc.).

7. Scaling

- Service is stateless and safe for horizontal scaling.

- Ensure proper load balancing for parallel requests.

### Example Usage (C# HttpClient)
```
var client = new HttpClient();
var response = await client.GetAsync("https://localhost:5001/api/weather");
var json = await response.Content.ReadAsStringAsync();
Console.WriteLine(json);
```

### License

MIT License