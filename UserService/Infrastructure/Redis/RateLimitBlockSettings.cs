namespace UserService.Infrastructure.Redis;

public class RateLimitBlockSettings
{
    public string BlockKeyPrefix { get; set; } = "ratelimit:block:";
}
