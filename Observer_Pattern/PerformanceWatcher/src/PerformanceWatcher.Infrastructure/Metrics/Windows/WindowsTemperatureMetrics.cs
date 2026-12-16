using PerformanceWatcher.Core.Models;
using PerformanceWatcher.Core.Pattern;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace PerformanceWatcher.Infrastructure.Metrics.Windows
{
    public sealed class WindowsTemperatureMetrics : IMetrics<TemperatureReading>
    {
        PerformanceCounter memoryCounter;
        Meter meter;
        MeterListener listener;
        TemperatureReading lastReading = new TemperatureReading("Performance", 0, DateTime.Now);

        public WindowsTemperatureMetrics()
        {
            //TODO: add LibreHardwareMonitorLib
        }

        public void Dispose()
        {
            memoryCounter.Dispose();
            meter.Dispose();
            listener.Dispose();
        }

        public TemperatureReading GetMetrics()
        {
            // Logic to get temperature metrics
            return lastReading;
        }
    }
}