using StackExchange.Redis;
using UserService.Domain.Repositories;

namespace UserService.Infrastructure.Redis;

public class UserBlockRepository : IUserBlockRepository
{
    private readonly IConnectionMultiplexer _redis;
    private readonly RateLimitsStatisticsRedisClient _client;

    public UserBlockRepository(IConnectionMultiplexer redis, RateLimitsStatisticsRedisClient client)
    {
        _redis = redis;
        _client = client;
    }

    public Task<bool> IsBlockedAsync(string userId, string endpoint, CancellationToken cancellationToken)
    {
        return _client.IsBlockedAsync(_redis.GetDatabase(), userId, endpoint, cancellationToken);
    }
}
