using PerformanceWatcher.Core.Pattern;
using PerformanceWatcher.Core.Models;

namespace PerformanceWatcher.Core.Pattern.Subjects
{
    public class CpuMonitor : ISubject
    {
        private readonly IMetrics<CpuReading> _cpuMetrics;
        private List<IObserver> _observers = new List<IObserver>();

        public CpuReading? LastReading { get; private set; }

        public CpuMonitor(IMetrics<CpuReading> cpuMetrics)
        {
            _cpuMetrics = cpuMetrics;
        }

        #region  Pattern Implementation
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
            {
                observer.Update(this);
            }
        }
        #endregion

        public void CheckCpuUsage()
        {
            // check SO before calling CPU measurements
            LastReading = _cpuMetrics.GetMetrics();
            
            Notify();
        }        
    }    
}