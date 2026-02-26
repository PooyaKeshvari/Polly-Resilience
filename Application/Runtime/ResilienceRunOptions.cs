namespace Polly.ResilienceDemo;

public sealed class ResilienceRunOptions
{
    public int TotalCalls { get; init; } = 10;
    public int DelayBetweenCallsMs { get; init; } = 400;
}
