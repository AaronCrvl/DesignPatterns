using PerformanceWatcher.Core.Pattern.Subjects;
using PerformanceWatcher.Infrastructure.Metrics.Windows;
using PerformanceWatcher.Infrastructure.Observers;

namespace PerformanceWatcher.Service;

public class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    List<dynamic> monitors;

    public Worker(ILogger<Worker> logger)
    {
        _logger = logger;

        var monitors = new List<dynamic>
            {
                new CpuMonitor(new WindowsCpuMetrics()),
                new MemoryMonitor(new WindowsMemoryMetrics()),
                new TemperatureMonitor(new WindowsTemperatureMetrics())
            };
        this.monitors = monitors;

        // a inscrição acontece uma vez, antes do laço
        var fileObserver = new FileObserver("performance-watcher.log");
        foreach (var monitor in monitors)
            monitor.Attach(fileObserver);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(5));

        do
        {         
            monitors.ForEach(monitor =>
            {
                if (monitor is CpuMonitor cpuMonitor)
                    cpuMonitor.CheckCpuUsage();

                else if (monitor is MemoryMonitor memoryMonitor)
                    memoryMonitor.CheckMemoryUsage();

                else if (monitor is TemperatureMonitor temperatureMonitor)
                    temperatureMonitor.CheckTemperature();
            });

        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }
}
