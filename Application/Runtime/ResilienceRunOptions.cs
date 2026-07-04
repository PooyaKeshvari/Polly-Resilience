namespace Polly.ResilienceDemo;

public sealed class ResilienceRunOptions
{
    public int TotalCalls { get; init; } = 15;
    public int DelayBetweenCallsMs { get; init; } = 500;
}
