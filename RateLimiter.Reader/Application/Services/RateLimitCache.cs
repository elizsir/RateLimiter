using System.Collections.Concurrent;
using RateLimiter.Reader.Domain.Models;

namespace RateLimiter.Reader.Application.Services;

public sealed class RateLimitCache
{
    private readonly ConcurrentDictionary<string, RateLimit> _limits = new();

    public void Set(RateLimit limit) => _limits[limit.Route] = limit;

    public IReadOnlyCollection<RateLimit> GetAll() => _limits.Values.ToArray();
}