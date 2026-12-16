using PerformanceWatcher.Core.Models;
using PerformanceWatcher.Core.Pattern;
using System.Diagnostics;
using System.Diagnostics.Metrics;

namespace PerformanceWatcher.Infrastructure.Metrics.Windows
{
    public sealed class WindowsCpuMetrics : IMetrics<CpuReading>
    {
        PerformanceCounter cpuCounter;
        Meter meter;
        MeterListener listener;
        CpuReading lastReading = new CpuReading(0, DateTime.Now);

        public WindowsCpuMetrics()
        {
            cpuCounter = new PerformanceCounter("Processor", "% Processor Time", "_Total");
            cpuCounter.NextValue();

            meter = new Meter("PerformanceWatcher.CPU", "1.0.0");
            meter.CreateObservableGauge("cpu_usage", () => cpuCounter.NextValue(),
                unit: "%", description: "CPU Usage Percentage");

            listener = new MeterListener();
            listener.InstrumentPublished = (instrument, listener) =>
            {
                if (instrument.Meter.Name == "PerformanceWatcher.CPU" && instrument.Name == "cpu_usage")
                    listener.EnableMeasurementEvents(instrument);

            };

            listener.SetMeasurementEventCallback<float>((instrument, measurement, tags, state) =>
            {
                lastReading = new CpuReading(measurement, DateTime.Now);
            });
            listener.Start();
        }

        public void Dispose()
        {
            cpuCounter.Dispose();
            meter.Dispose();
            listener.Dispose();
        }

        public CpuReading GetMetrics()
        {
            listener.RecordObservableInstruments();
            return lastReading;
        }
    }
}

/*  DevNotes

    Working with this diagnostics and metrics library was a bit unusual. The whole structure is fully modular.
    First, we set up a metrics reader with PerformanceCounter, which collects the CPU usage data. Then we create a
    Meter to publish these metrics and an ObservableGauge to measure CPU usage as a percentage.

    On its own, PerformanceCounter doesn't store or send any values; it only reads them. The Meter is the communication
    channel between PerformanceCounter and the listener. Nothing is pushed: the listener requests a collection, which
    triggers the gauge's callback, and the callback calls PerformanceCounter.NextValue(). The listener then receives
    the measured values and stores them in a list of metrics.

*/