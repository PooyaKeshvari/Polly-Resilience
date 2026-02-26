# Polly Resilience Demo

Console project that simulates unstable external calls and applies resilience policies.

## Implemented Policies
- `Retry` with incremental backoff.
- `Circuit Breaker` to stop repeated pressure on failing dependency.
- `Timeout` to bound latency.
- `Fallback` to return safe response when all else fails.

## Structure
- `Program.cs`: executes multiple sample calls through policy pipeline.
- `Policies/ResiliencePolicyBuilder.cs`: composes policies into a reusable wrap.
- `Services/UnreliableExternalService.cs`: simulates transient failures and random latency.

## Run
```bash
dotnet run --project src/Polly-Resilience/Polly.ResilienceDemo.csproj
```

## Interview Talking Points
- Policy ordering and why fallback is outermost.
- Differences between transient vs permanent failures.
- Risks of retrying non-idempotent operations.
