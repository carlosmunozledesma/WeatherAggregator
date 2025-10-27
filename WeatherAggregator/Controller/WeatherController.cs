using Microsoft.AspNetCore.Mvc;
using WeatherAggregator.Services;
using WeatherAggregator.Models;

namespace WeatherAggregator.Controller;

/// <summary>
/// Controller that provides aggregated weather data.
/// </summary>

[ApiController]
[Route("api/[controller]")] // -> api/weather
public class WeatherController : ControllerBase
{
    private readonly IWeatherService _weatherService;
    public WeatherController(IWeatherService weatherService)
    {
        _weatherService = weatherService;
    }

    /// <summary>
    /// Returns weather data from multiple simulated sources and their average.
    /// </summary>
    /// 
    /// <remarks>
    /// Sample request:
    ///
    ///     GET /api/weather
    ///
    /// Sample response:
    ///
    ///     {
    ///        "sources": {
    ///          "SourceA": 22.3,
    ///          "SourceB": 21.9,
    ///          "SourceC": 23.1
    ///        },
    ///        "average": 22.4
    ///     }
    ///
    /// </remarks>
    [HttpGet]
    [ProducesResponseType(typeof(WeatherResult), 200)]
    [ProducesResponseType(499)]
    [ProducesResponseType(500)]
    public async Task<ActionResult<WeatherResult>> GetWeather(CancellationToken token)
    {
        try
        {
            // Call service
            var result = await _weatherService.GetAggregatedWeatherAsync(token);
            // Return 200 OK with result
            return Ok(result);
        }
        catch (OperationCanceledException)
        {
            return StatusCode(499, "Client canceled request");
        }
        catch (Exception ex)
        {
            return Problem(ex.Message); // Handle unexpected errors gracefully
        }
    }
}
