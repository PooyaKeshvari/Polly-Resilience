namespace Polly.ResilienceDemo;

public sealed class RunSummary
{
    private int _successCount;
    private int _fallbackCount;
    private int _failedCount;

    public int TotalCalls => _successCount + _fallbackCount + _failedCount;

    public void TrackSuccess()
    {
        _successCount++;
    }

    public void TrackFallback()
    {
        _fallbackCount++;
    }

    public void TrackFailure()
    {
        _failedCount++;
    }

    public void Print(string title = "Run Summary")
    {
        var total = Math.Max(1, TotalCalls);
        var successRate = (_successCount * 100.0) / total;
        var fallbackRate = (_fallbackCount * 100.0) / total;
        var failureRate = (_failedCount * 100.0) / total;

        Console.WriteLine($"\n=== {title} ===");
        Console.WriteLine($"Total Calls: {TotalCalls}");
        Console.WriteLine($"Successes : {_successCount} ({successRate:N1}%)");
        Console.WriteLine($"Fallbacks : {_fallbackCount} ({fallbackRate:N1}%)");
        Console.WriteLine($"Failures  : {_failedCount} ({failureRate:N1}%)");
    }
}
