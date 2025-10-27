using WeatherAggregator.Services;
using System.Threading;

namespace WeatherAggregator.Tests;

public class WeatherServiceTests
{
    [Fact]
    public async Task GetAggregatedWeatherAsync_ReturnsResult()
    {
        // Arrange
        var service = new WeatherService();

        // Act
        var result = await service.GetAggregatedWeatherAsync(CancellationToken.None);

        // Assert
        Assert.NotNull(result);
        Assert.NotEmpty(result.Sources);
        Assert.InRange(result.Average, 15, 30);
    }

    [Fact]
    public async Task GetAggregatedWeatherAsync_Cancellation_Works()
    {
        // Arrange
        var service = new WeatherService();
        using var cts = new CancellationTokenSource(10);

        // Act + Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() =>
            service.GetAggregatedWeatherAsync(cts.Token));
    }
}
