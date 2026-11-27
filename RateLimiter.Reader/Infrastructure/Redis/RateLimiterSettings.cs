namespace RateLimiter.Reader.Infrastructure.Redis;

public sealed class RateLimiterSettings
{
    public TimeSpan RpmWindow { get; set; } = TimeSpan.FromMinutes(1);
    public TimeSpan BlockTtl { get; set; } = TimeSpan.FromMinutes(5);
    public string BlockKeyPrefix { get; set; } = "ratelimit:block:";
    public string CounterKeyPrefix { get; set; } = "ratelimit:rpm:";
}