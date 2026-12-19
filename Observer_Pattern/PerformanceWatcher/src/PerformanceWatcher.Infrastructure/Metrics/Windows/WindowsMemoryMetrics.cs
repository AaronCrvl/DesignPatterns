using PerformanceWatcher.Core.Models;
using PerformanceWatcher.Core.Pattern;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace PerformanceWatcher.Infrastructure.Metrics.Windows
{
    public sealed class WindowsMemoryMetrics : IMetrics<MemoryReading>
    {
        PerformanceCounter memoryCounter;
        Meter meter;
        MeterListener listener;
        MemoryReading lastReading = new MemoryReading(0, DateTime.Now);

        public WindowsMemoryMetrics()
        {
            memoryCounter = new PerformanceCounter("Memory", "Available MBytes");
            memoryCounter.NextValue();

            meter = new Meter("PerformanceWatcher.Memory", "1.0.0");
            meter.CreateObservableGauge("memory_usage", () => memoryCounter.NextValue(),
                unit: "MB", description: "Available Memory");

            listener = new MeterListener();
            listener.InstrumentPublished = (instrument, listener) =>
            {
                if (instrument.Meter.Name == "PerformanceWatcher.Memory" && instrument.Name == "memory_usage")
                    listener.EnableMeasurementEvents(instrument);

            };

            listener.SetMeasurementEventCallback<float>((instrument, measurement, tags, state) =>
            {
                lastReading = new MemoryReading((long)measurement, DateTime.Now);
            });
            listener.Start();
        }

        public void Dispose()
        {
            memoryCounter.Dispose();
            meter.Dispose();
            listener.Dispose();                        
        }

        public MemoryReading GetMetrics()
        {
            listener.RecordObservableInstruments();
            return lastReading;
        }
    }
}