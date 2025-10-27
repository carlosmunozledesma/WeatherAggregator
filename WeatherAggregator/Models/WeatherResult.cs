using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WeatherAggregator.Models
{
    /// <summary>
    /// Represents aggregated weather data.
    /// </summary>
    public class WeatherResult
    {
        public Dictionary<string, double> Sources { get; set; } = new();
        public double Average { get; set; }
    }
}
