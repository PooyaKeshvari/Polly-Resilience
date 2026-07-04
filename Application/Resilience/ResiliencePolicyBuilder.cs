using Polly;
using Polly.CircuitBreaker;
using Polly.Timeout;

namespace Polly.ResilienceDemo;

public static class ResiliencePolicyBuilder
{
    public static IAsyncPolicy<string> Create()
    {
        IAsyncPolicy<string> retryPolicy = Policy<string>
            .Handle<HttpRequestException>()
            .Or<TimeoutRejectedException>()
            .WaitAndRetryAsync(
                retryCount: 3,
                sleepDurationProvider: (attempt) => TimeSpan.FromMilliseconds(250 * attempt),
                onRetry: (exception, delay, retryAttempt, _) =>
                {
                    Console.WriteLine(
                        $"Retry #{retryAttempt} after {delay.TotalMilliseconds}ms because: {exception.Exception.Message}");
                });

        IAsyncPolicy<string> circuitBreakerPolicy = Policy<string>
            .Handle<HttpRequestException>()
            .Or<TimeoutRejectedException>()
            .CircuitBreakerAsync(
                handledEventsAllowedBeforeBreaking: 2,
                durationOfBreak: TimeSpan.FromSeconds(2),
                onBreak: (exception, breakDelay) =>
                {
                    Console.WriteLine($"Circuit OPEN for {breakDelay.TotalSeconds}s due to: {exception.Exception.Message}");
                },
                onReset: () => Console.WriteLine("Circuit CLOSED. Calls are allowed again."));

        IAsyncPolicy<string> timeoutPolicy = Policy.TimeoutAsync<string>(
            timeout: TimeSpan.FromMilliseconds(700),
            timeoutStrategy: TimeoutStrategy.Optimistic);

        IAsyncPolicy<string> fallbackPolicy = Policy<string>
            .Handle<Exception>()
            .FallbackAsync(
                fallbackAction: (_) => Task.FromResult("Fallback response (cache/default)."),
                onFallbackAsync: (exception) =>
                {
                    Console.WriteLine($"Fallback activated because: {exception.Exception.Message}");
                    return Task.CompletedTask;
                });

        return Policy.WrapAsync(fallbackPolicy, retryPolicy, circuitBreakerPolicy, timeoutPolicy);
    }
}
