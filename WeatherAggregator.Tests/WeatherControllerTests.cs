using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.VisualStudio.TestPlatform.TestHost;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace WeatherAggregator.Tests;

public class WeatherControllerTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public WeatherControllerTests(WebApplicationFactory<Program> factory)
    {
        // Create an in-memory test server
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task GetWeather_ReturnsSuccess()
    {
        // Act
        var response = await _client.GetAsync("/api/weather");

        // Assert
        response.EnsureSuccessStatusCode(); // Status code 200-299
        var json = await response.Content.ReadAsStringAsync();
        Assert.Contains("sources", json);
        Assert.Contains("average", json);
    }
}
