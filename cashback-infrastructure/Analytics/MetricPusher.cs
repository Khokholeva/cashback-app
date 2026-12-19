using Prometheus;

public sealed class MetricsPusherService : IDisposable
{
    private MetricPusher? _pusher;

    public void Start(string instanceId)
    {
        _pusher = new MetricPusher(new MetricPusherOptions
        {
            Endpoint = "http://153.51.187.223:9091/metrics",
            Job = "cashback",
            Instance = instanceId,
            IntervalMilliseconds = 10000,
            OnError = ex => System.Diagnostics.Debug.WriteLine($"[MetricsPush] {ex}")
        });

        _pusher.Start();
    }

    public void Dispose() => _pusher?.Dispose();
}