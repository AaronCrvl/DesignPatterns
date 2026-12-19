using PerformanceWatcher.Core.Models;
using PerformanceWatcher.Core.Pattern;

namespace PerformanceWatcher.Core.Pattern.Subjects;

public class MemoryMonitor : ISubject
{
    private readonly IMetrics<MemoryReading> _memoryMetrics;
    private readonly List<IObserver> _observers = new();

    public MemoryReading? LastReading { get; private set; }

    public MemoryMonitor(IMetrics<MemoryReading> memoryMetrics)
    {
        _memoryMetrics = memoryMetrics;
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

    public void CheckMemoryUsage()
    {
        LastReading = _memoryMetrics.GetMetrics();
        Notify();
    }
}
