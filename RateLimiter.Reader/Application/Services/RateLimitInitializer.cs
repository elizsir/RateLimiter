using RateLimiter.Reader.Application.Abstractions;

namespace RateLimiter.Reader.Application.Services;

public sealed class RateLimitInitializer : IHostedService
{
    private readonly IRateLimitService _service;

    public RateLimitInitializer(IRateLimitService service) => _service = service;

    public Task StartAsync(CancellationToken cancellationToken)
    {
        return _service.InitializeAsync(CancellationToken.None);
    }

    public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
}