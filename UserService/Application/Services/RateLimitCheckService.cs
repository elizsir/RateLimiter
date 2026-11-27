using UserService.Application.Abstractions;
using UserService.Domain.Repositories;

namespace UserService.Application.Services;

public class RateLimitCheckService : IRateLimitCheckService
{
    private readonly IUserBlockRepository _userBlockRepository;

    public RateLimitCheckService(IUserBlockRepository userBlockRepository)
    {
        _userBlockRepository = userBlockRepository;
    }

    public Task<bool> IsBannedAsync(string userId, string endpoint, CancellationToken ct)
    {
        return _userBlockRepository.IsBlockedAsync(userId, endpoint, ct);
    }
}
