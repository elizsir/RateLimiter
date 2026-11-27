using RateLimiter.Reader.Application.Abstractions;
using RateLimiter.Reader.Domain.Models;
using RateLimiter.Reader.Domain.Repositories;

namespace RateLimiter.Reader.Application.Services;

public sealed class RateLimitService : IRateLimitService
{
    private readonly IRateLimitRepository _repository;
    private readonly RateLimitCache _cache;

    public RateLimitService(IRateLimitRepository repository, RateLimitCache cache)
    {
        _repository = repository;
        _cache = cache;
    }

    public async Task InitializeAsync(CancellationToken ct)
    {
        var limits = _repository.LoadLimitsAsync(ct);
        await foreach (var limit in limits)
        {
            _cache.Set(limit);
        }

        _ = Task.Factory.StartNew(
            () => ProcessChangesAsync(ct),
            CancellationToken.None,
            TaskCreationOptions.LongRunning,
            TaskScheduler.Default);
    }

    public IReadOnlyCollection<RateLimit> GetAllLimits() => _cache.GetAll();

    private async Task ProcessChangesAsync(CancellationToken ct)
    {
        var limits = _repository.WatchLimitsAsync(ct);
        await foreach (var limit in limits)
        {
            _cache.Set(limit);
        }
    }
}