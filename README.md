# Polly Resilience Demo

Console project that simulates unstable external calls and applies resilience policies.

## Implemented Policies
- `Retry` with incremental backoff.
- `Circuit Breaker` to stop repeated pressure on failing dependency.
- `Timeout` to bound latency.
- `Fallback` to return safe response when all else fails.

## Structure
- `Program.cs`: executes multiple sample calls through the policy pipeline.
- `Application/Resilience/ResiliencePolicyBuilder.cs`: composes policies into a reusable wrap.
- `Application/Runtime/`: runner and summary types that drive the demo calls.
- `Infrastructure/External/UnreliableExternalService.cs`: simulates transient failures and random latency.

## Run
```bash
dotnet run --project Polly.ResilienceDemo.csproj
```

Optional arguments: `dotnet run --project Polly.ResilienceDemo.csproj -- <totalCalls> <delayBetweenCallsMs> <burstParallelCalls>`
