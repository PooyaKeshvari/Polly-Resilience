namespace Polly.ResilienceDemo;

public sealed class UnreliableExternalService
{
    public async Task<string> CallAsync(CancellationToken cancellationToken)
    {
        int random = Random.Shared.Next(1, 101);

        await Task.Delay(Random.Shared.Next(100, 1000), cancellationToken);

        if (random <= 50)
        {
            throw new HttpRequestException("Transient network error.");
        }

        return "External service responded with success.";
    }
}
