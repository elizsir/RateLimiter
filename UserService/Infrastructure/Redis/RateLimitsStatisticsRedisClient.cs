using Microsoft.Extensions.Options;
using StackExchange.Redis;

namespace UserService.Infrastructure.Redis;

public class RateLimitsStatisticsRedisClient
{
    private readonly RateLimitBlockSettings _settings;

    public RateLimitsStatisticsRedisClient(IOptions<RateLimitBlockSettings> options)
    {
        _settings = options.Value;
    }

    public Task<bool> IsBlockedAsync(IDatabase database, string userId, string endpoint, CancellationToken cancellationToken)
    {
        var key = BlockKey(userId, endpoint);
        return database.KeyExistsAsync(key).WaitAsync(cancellationToken);
    }

    private RedisKey BlockKey(string userId, string endpoint) =>
        $"{_settings.BlockKeyPrefix}{userId}:{endpoint}";
}
