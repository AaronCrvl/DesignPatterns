using PerformanceWatcher.Core.Pattern;
using PerformanceWatcher.Core.Pattern.Subjects;

namespace PerformanceWatcher.Infrastructure.Observers
{
    public class FileObserver : IObserver
    {
        private readonly string _path;

        public FileObserver(string path)
        {
            _path = path;
            var directory = Path.GetDirectoryName(_path);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);
        }

        public void Update(ISubject subject)
        {
            if (subject is CpuMonitor cpu)
                Write($"CPU: {cpu.LastReading?.UsagePercent:F1}%");
            else if (subject is MemoryMonitor memory)
                Write($"Memory available: {memory.LastReading?.AvailableMb} MB");
            else if (subject is TemperatureMonitor temperature)
                Write($"Temperature ({temperature.LastReading?.Sensor}): {temperature.LastReading?.Celsius:F1} °C");
        }

        private void Write(string line)
        {
            using var fs = new FileStream(_path, FileMode.Append, FileAccess.Write, FileShare.ReadWrite);
            using var sw = new StreamWriter(fs);
            sw.WriteLine($"{DateTime.Now:yyyy-MM-dd HH:mm:ss};{line}");
        }
    }
}
