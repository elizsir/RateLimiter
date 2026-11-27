using MongoDB.Bson.Serialization.Attributes;

namespace RateLimiter.Reader.Infrastructure.Mongo.Entities;

[BsonIgnoreExtraElements]
public record RateLimitEntity
{
    [BsonElement("route")]
    public string Route { get; set; } = string.Empty;

    [BsonElement("requests_per_minute")]
    public int RequestsPerMinute { get; set; }
}
