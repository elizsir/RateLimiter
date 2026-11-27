using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RateLimiter.Writer.Infrastructure.Mongo.Entities;

namespace RateLimiter.Writer.Infrastructure.Mongo;

public class MongoContext
{
    private readonly IMongoClient _client;
    private readonly IMongoDatabase _database;

    public IMongoCollection<RateLimitEntity> RateLimits { get; }

    public MongoContext(IOptions<DatabaseSettings> options)
    {
        var settings = options.Value;
        _client = new MongoClient(settings.Connection);
        _database = _client.GetDatabase(settings.DatabaseName);
        RateLimits = _database.GetCollection<RateLimitEntity>(settings.CollectionName);

        var routeIndex = new CreateIndexModel<RateLimitEntity>(
            Builders<RateLimitEntity>.IndexKeys.Ascending(x => x.Route),
            new CreateIndexOptions { Unique = true });
        RateLimits.Indexes.CreateOne(routeIndex);
    }
}
