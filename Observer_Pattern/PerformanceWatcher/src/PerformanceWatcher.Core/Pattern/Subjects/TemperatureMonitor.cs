using PerformanceWatcher.Core.Models;
using PerformanceWatcher.Core.Pattern;

namespace PerformanceWatcher.Core.Pattern.Subjects;

public class TemperatureMonitor : ISubject
{
    private readonly IMetrics<TemperatureReading> _temperatureMetrics;
    private readonly List<IObserver> _observers = new();

    public TemperatureReading? LastReading { get; private set; }

    public TemperatureMonitor(IMetrics<TemperatureReading> temperatureMetrics)
    {
        _temperatureMetrics = temperatureMetrics;
    }

    public void Attach(IObserver observer)
    {
        _observers.Add(observer);
    }

    public void Detach(IObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify()
    {
        foreach (var observer in _observers)
            observer.Update(this);
    }

    public void CheckTemperature()
    {
        LastReading = _temperatureMetrics.GetMetrics();
        Notify();
    }
}
