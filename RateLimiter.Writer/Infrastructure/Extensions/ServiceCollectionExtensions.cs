using RateLimiter.Writer.Domain.Repositories;
using RateLimiter.Writer.Infrastructure.Mongo;
using RateLimiter.Writer.Infrastructure.Mongo.Mappers;
using RateLimiter.Writer.Infrastructure.Mongo.Repositories;

namespace RateLimiter.Writer.Infrastructure.Extensions;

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

        return services;
    }
}