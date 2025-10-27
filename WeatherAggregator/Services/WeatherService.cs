using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WeatherAggregator.Models;

namespace WeatherAggregator.Services;

/// <summary>
/// Simulated weather service that calls three fake async sources
/// and calculates their average.
/// </summary>
public class WeatherService : IWeatherService
{
    // Random.Shared is thread-safe and can be safely used across threads
    private readonly Random _random = Random.Shared;

    public async Task<WeatherResult> GetAggregatedWeatherAsync(CancellationToken cancellationToken)
    {
        // List of fake data sources
        var sources = new[] { "SourceA", "SourceB", "SourceC" };

        // Start all tasks in parallel
        var tasks = sources.Select(src => GetWeatherSafeAsync(src, cancellationToken)).ToArray();

        // Wait for all tasks to complete
        var results = await Task.WhenAll(tasks);

        // keep only successful results
        var successfulResults = results.Where(r => r.Success).ToList();

        // Build dictionary of source results
        var sourceTemps = successfulResults.ToDictionary(r => r.Source, r => Math.Round(r.Temperature, 1));

        // Calculate average temperature
        var average = successfulResults.Any()
            ? Math.Round(successfulResults.Average(r => r.Temperature), 1)
            : 0.0;

        // Return result DTO
        return new WeatherResult
        {
            Sources = sourceTemps,
            Average = average
        };
    }

    // Represents a result from a single source, including errors.
    private record SourceResult(string Source, bool Success, double Temperature, string? ErrorMessage);

    // Simulates a single asynchronous weather API call.
    // Uses Task.Delay and random chance to simulate latency and failure.
    private async Task<SourceResult> GetWeatherSafeAsync(string source, CancellationToken cancellationToken)
    {
        try
        {
            // Simulate network delay
            await Task.Delay(_random.Next(500, 2000), cancellationToken);
            // Simulate a chance of failure
            if (_random.NextDouble() < 0.2) // 20% chance to fail
            {
                throw new Exception($"{source} failed to respond.");
            }
            // Random temperature between 20°C and 25°C
            var temperature = 20 + _random.NextDouble() * 5;

            return new SourceResult(source, true, temperature, null);
        }
        catch (TaskCanceledException)
        {
            throw new OperationCanceledException(cancellationToken);
        }
        catch (OperationCanceledException)
        {
            // Rethrow so caller knows operation was canceled
            throw;
        }
        catch (Exception ex)
        {
            // Return failure instead of throwing
            return new SourceResult(source, false, 0.0, ex.Message);
        }
    }
}
