namespace UserService.Application.Abstractions;

public interface IRateLimitCheckService
{
    Task<bool> IsBannedAsync(string userId, string endpoint, CancellationToken ct);
}