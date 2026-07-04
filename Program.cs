using Polly.ResilienceDemo;

Console.WriteLine("=== Polly Resilience Demo ===");

var service = new UnreliableExternalService();
var resiliencePolicy = ResiliencePolicyBuilder.Create();
var runner = new ResilienceDemoRunner(service, resiliencePolicy);

var options = new ResilienceRunOptions
{
    TotalCalls = ParseArg(args, index: 0, fallback: 15, min: 1, max: 50),
    DelayBetweenCallsMs = ParseArg(args, index: 1, fallback: 500, min: 0, max: 5000)
};

var summary = await runner.RunAsync(options, CancellationToken.None);
summary.Print();

var burstParallelCalls = ParseArg(args, index: 2, fallback: 0, min: 0, max: 100);
if (burstParallelCalls > 0)
{
    Console.WriteLine($"\nRunning burst scenario with {burstParallelCalls} parallel calls...");
    var burstSummary = await runner.RunBurstAsync(burstParallelCalls, CancellationToken.None);
    burstSummary.Print("Burst Summary");
}

static int ParseArg(string[] args, int index, int fallback, int min, int max)
{
    if (args.Length <= index || !int.TryParse(args[index], out var parsed))
    {
        return fallback;
    }

    return Math.Clamp(parsed, min, max);
}
