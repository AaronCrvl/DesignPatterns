using PerformanceWatcher.Core.Pattern.Subjects;

namespace PerformanceWatcher.Console.Pattern.Observers
{
    public class ConsoleObserver
    {
        public string  GetMetrics()
        {
            var results = $"""
                CPU Usage: {new WindowsCpuMonitor().LastReading?.Usage}%
                Memory Usage: {new WindowsMemoryMonitor().LastReading?.AvailableMemory} MB
                Temperature: {new WindowsTemperatureMonitor().LastReading?.Temperature} °C
            """;

            return results;
        }
    }
}