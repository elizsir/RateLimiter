using RateLimiter.Reader.Domain.Repositories;
using RateLimiter.Reader.Infrastructure.Kafka;
using RateLimiter.Reader.Infrastructure.Mongo;
using RateLimiter.Reader.Infrastructure.Mongo.Mappers;
using RateLimiter.Reader.Infrastructure.Mongo.Repositories;
using RateLimiter.Reader.Infrastructure.Redis;
using RateLimiter.Reader.Application.Abstractions;
using StackExchange.Redis;

namespace RateLimiter.Reader.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Mongo")
                               ?? throw new InvalidOperationException("Connection string 'Mongo' is not configured.");

        var databaseName = configuration.GetSection("Mongo")["DatabaseName"]
                           ?? throw new InvalidOperationException("Mongo database name is not configured.");

        var collectionName = configuration.GetSection("Mongo")["CollectionName"]
                             ?? throw new InvalidOperationException("Mongo collection name is not configured.");

        services.Configure<DatabaseSettings>(o =>
        {
            o.Connection = connectionString;
            o.DatabaseName = databaseName;
            o.CollectionName = collectionName;
        });

        services.AddSingleton<MongoContext>();
        services.AddSingleton<RateLimitEntityMapper>();
        services.AddSingleton<IRateLimitRepository, MongoRateLimitRepository>();

        var kafka = configuration.GetSection("Kafka");
        var bootstrapServers = kafka["BootstrapServers"]
                               ?? throw new InvalidOperationException("Kafka bootstrap servers are not configured.");
        var topic = kafka["Topic"]
                    ?? throw new InvalidOperationException("Kafka topic is not configured.");
        var groupId = kafka["GroupId"]
                      ?? throw new InvalidOperationException("Kafka group id is not configured.");

        services.Configure<KafkaSettings>(o =>
        {
            o.BootstrapServers = bootstrapServers;
            o.Topic = topic;
            o.GroupId = groupId;
        });

        var rateLimiterSection = configuration.GetSection("RateLimiter");
        services.Configure<RateLimiterSettings>(rateLimiterSection);

        var redisConnectionString = configuration.GetConnectionString("Redis")
                                    ?? throw new InvalidOperationException("Redis connection string is not configured.");
        
        services.AddSingleton<IConnectionMultiplexer>(_ => ConnectionMultiplexer.Connect(redisConnectionString));
        services.AddSingleton<IRateLimitStore, RateLimitStore>();

        return services;
    }

    public static IServiceCollection AddUserRequestConsumer(this IServiceCollection services)
    {
        services.AddHostedService<UserRequestConsumer>();
        return services;
    }
}
