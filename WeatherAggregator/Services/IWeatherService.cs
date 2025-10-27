using WeatherAggregator.Models;

namespace WeatherAggregator.Services;

/// <summary>
/// Defines a contract for any service that can aggregate weather data
/// from multiple asynchronous sources.
/// </summary>
public interface IWeatherService
{
    /// <summary>
    /// Fetches weather data from multiple sources asynchronously
    /// and returns the aggregated result.
    /// </summary>
    /// <param name="cancellationToken">A token that can cancel the operation.</param>
    /// <returns>The aggregated weather result containing sources and average temperature.</returns>
    public Task<WeatherResult> GetAggregatedWeatherAsync(CancellationToken cancellationToken);
}
