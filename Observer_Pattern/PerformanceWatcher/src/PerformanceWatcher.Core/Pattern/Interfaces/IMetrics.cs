namespace PerformanceWatcher.Core.Pattern
{
    public interface IMetrics<T> : IDisposable
    {
        T GetMetrics();        
    }
}
