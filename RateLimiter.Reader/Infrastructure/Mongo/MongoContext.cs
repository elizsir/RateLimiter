using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RateLimiter.Reader.Infrastructure.Mongo.Entities;

namespace RateLimiter.Reader.Infrastructure.Mongo;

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
    }
}
