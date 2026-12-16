using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace PerformanceWatcher.Core.Models
{
    public record TemperatureReading(string Sensor, float Celsius, DateTime Timestamp);
}