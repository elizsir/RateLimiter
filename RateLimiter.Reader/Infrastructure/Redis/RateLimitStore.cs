using Microsoft.Extensions.Options;
using RateLimiter.Reader.Application.Abstractions;
using StackExchange.Redis;

namespace RateLimiter.Reader.Infrastructure.Redis;

public sealed class RateLimitStore : IRateLimitStore
{
    private readonly IConnectionMultiplexer _redis;
    private readonly RateLimiterSettings _settings;
    private const string BlockedFlagValue = "1";

    public RateLimitStore(IConnectionMultiplexer redis, IOptions<RateLimiterSettings> options)
    {
        _redis = redis;
        _settings = options.Value;
    }

    private IDatabase Db => _redis.GetDatabase();

    private RedisKey BlockKey(int userId, string endpoint) =>
        $"{_settings.BlockKeyPrefix}{userId}:{endpoint}";

    private RedisKey CounterKey(int userId, string endpoint) =>
        $"{_settings.CounterKeyPrefix}{userId}:{endpoint}";

    public Task<bool> IsBlockedAsync(int userId, string endpoint, CancellationToken ct) =>
        Db.KeyExistsAsync(BlockKey(userId, endpoint));

    public Task BlockAsync(int userId, string endpoint, CancellationToken ct) =>
        Db.StringSetAsync(BlockKey(userId, endpoint), BlockedFlagValue, _settings.BlockTtl);

    public async Task<long> IncrementRpmAsync(int userId, string endpoint, CancellationToken ct)
    {
        var key = CounterKey(userId, endpoint);
        var value = await Db.StringIncrementAsync(key);
        if (value == 1)
        {
            await Db.KeyExpireAsync(key, _settings.RpmWindow);
        }

        return value;
    }
}
