using RateLimiter.Reader.Domain.Models;

namespace RateLimiter.Reader.Application.Abstractions;

public interface IRateLimitService
{
    Task InitializeAsync(CancellationToken ct);
    IReadOnlyCollection<RateLimit> GetAllLimits();
}