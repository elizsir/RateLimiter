namespace RateLimiter.Reader.Application.Abstractions;

public interface IRateLimitStore
{
    Task<bool> IsBlockedAsync(int userId, string endpoint, CancellationToken ct);
    Task BlockAsync(int userId, string endpoint, CancellationToken ct);
    Task<long> IncrementRpmAsync(int userId, string endpoint, CancellationToken ct);
}