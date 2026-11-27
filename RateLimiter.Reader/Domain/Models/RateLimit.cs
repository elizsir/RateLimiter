namespace RateLimiter.Reader.Domain.Models;

public record RateLimit
{
    public string Route { get; }
    public int RequestsPerMinute { get; }

    public RateLimit(string route, int requestsPerMinute)
    {
        Route = route;
        RequestsPerMinute = requestsPerMinute;
    }
}
