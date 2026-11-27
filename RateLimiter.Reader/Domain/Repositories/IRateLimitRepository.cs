using RateLimiter.Reader.Domain.Models;

namespace RateLimiter.Reader.Domain.Repositories;

public interface IRateLimitRepository
{
    IAsyncEnumerable<RateLimit> LoadLimitsAsync(CancellationToken ct);
    
    IAsyncEnumerable<RateLimit> WatchLimitsAsync(CancellationToken ct);
}
