using System.Diagnostics;
using Polly;

namespace Polly.ResilienceDemo;

public sealed class ResilienceDemoRunner
{
    private readonly UnreliableExternalService _service;
    private readonly IAsyncPolicy<string> _resiliencePolicy;

    public ResilienceDemoRunner(
        UnreliableExternalService service,
        IAsyncPolicy<string> resiliencePolicy)
    {
        _service = service;
        _resiliencePolicy = resiliencePolicy;
    }

    public async Task<RunSummary> RunAsync(ResilienceRunOptions options, CancellationToken cancellationToken)
    {
        var summary = new RunSummary();

        for (int i = 1; i <= options.TotalCalls; i++)
        {
            Console.WriteLine($"\nCall #{i}");
            var stopwatch = Stopwatch.StartNew();

            try
            {
                string result = await _resiliencePolicy.ExecuteAsync(
                    token => _service.CallAsync(token),
                    cancellationToken);

                stopwatch.Stop();
                Console.WriteLine($"Result: {result}");
                Console.WriteLine($"Elapsed: {stopwatch.ElapsedMilliseconds} ms");

                if (result.StartsWith("Fallback", StringComparison.OrdinalIgnoreCase))
                {
                    summary.TrackFallback();
                }
                else
                {
                    summary.TrackSuccess();
                }
            }
            catch (Exception ex)
            {
                stopwatch.Stop();
                summary.TrackFailure();
                Console.WriteLine($"Unhandled failure after {stopwatch.ElapsedMilliseconds} ms: {ex.Message}");
            }

            if (i < options.TotalCalls)
            {
                await Task.Delay(options.DelayBetweenCallsMs, cancellationToken);
            }
        }

        return summary;
    }

    public async Task<RunSummary> RunBurstAsync(int parallelCalls, CancellationToken cancellationToken)
    {
        var summary = new RunSummary();
        var sync = new object();
        var normalizedParallelCalls = Math.Clamp(parallelCalls, 1, 100);

        var tasks = Enumerable.Range(1, normalizedParallelCalls).Select(async callNumber =>
        {
            try
            {
                var result = await _resiliencePolicy.ExecuteAsync(
                    token => _service.CallAsync(token),
                    cancellationToken);

                Console.WriteLine($"Burst Call #{callNumber} => {result}");

                lock (sync)
                {
                    if (result.StartsWith("Fallback", StringComparison.OrdinalIgnoreCase))
                    {
                        summary.TrackFallback();
                    }
                    else
                    {
                        summary.TrackSuccess();
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Burst Call #{callNumber} failed: {ex.Message}");
                lock (sync)
                {
                    summary.TrackFailure();
                }
            }
        });

        await Task.WhenAll(tasks);
        return summary;
    }
}
