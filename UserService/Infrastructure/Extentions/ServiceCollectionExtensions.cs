using StackExchange.Redis;
using UserService.Domain.Repositories;
using UserService.Infrastructure.Postgres;
using UserService.Infrastructure.Postgres.Mappers;
using UserService.Infrastructure.Postgres.Repositories;
using UserService.Infrastructure.Redis;

namespace UserService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Postgres")
                               ?? throw new InvalidOperationException("Connection string 'Postgres' is not configured.");

        services.Configure<DatabaseSettings>(o => o.Connection = connectionString);

        services.AddSingleton<DapperContext>();
        services.AddSingleton<UserEntityMapper>();
        services.AddSingleton<IUserRepository, PostgresUserRepository>();

        var redisConnectionString = configuration.GetConnectionString("Redis")
                                    ?? throw new InvalidOperationException("Connection string 'Redis' is not configured.");
        var blockKeyPrefix = configuration.GetSection("RateLimiter")["BlockKeyPrefix"]
                             ?? throw new InvalidOperationException("Rate limiter block key prefix is not configured.");

        services.Configure<RateLimitBlockSettings>(o => o.BlockKeyPrefix = blockKeyPrefix);
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));
        services.AddSingleton<RateLimitsStatisticsRedisClient>();
        services.AddSingleton<IUserBlockRepository, UserBlockRepository>();

        return services;
    }
}