using RateLimiter.Writer.Domain.Models;

namespace RateLimiter.Writer.Application.Abstractions;

public interface IRateLimitService
{
    Task<RateLimit?> CreateLimitAsync(RateLimit limit, CancellationToken cancellationToken);
    Task<int?> GetLimitByRouteAsync(string route, CancellationToken cancellationToken);
    Task<RateLimit?> UpdateLimitAsync(RateLimit limit, CancellationToken cancellationToken);
    Task DeleteLimitAsync(string route, CancellationToken cancellationToken);
}