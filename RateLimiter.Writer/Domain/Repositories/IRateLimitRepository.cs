using RateLimiter.Writer.Domain.Models;

namespace RateLimiter.Writer.Domain.Repositories;

public interface IRateLimitRepository
{
    Task<RateLimit?> CreateLimitAsync(RateLimit limit, CancellationToken cancellationToken);
    Task<RateLimit?> GetRateLimitByRouteAsync(string route, CancellationToken cancellationToken);
    Task<RateLimit?> UpdateLimitAsync(RateLimit limit, CancellationToken cancellationToken);
    Task DeleteLimitAsync(string route, CancellationToken cancellationToken);
}