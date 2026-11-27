using Riok.Mapperly.Abstractions;
using RateLimiter.Writer.Domain.Models;
using RateLimiter.Writer.Infrastructure.Mongo.Entities;

namespace RateLimiter.Writer.Infrastructure.Mongo.Mappers;

[Mapper]
public partial class RateLimitEntityMapper
{
    public partial RateLimit ToDomain(RateLimitEntity entity);

    public partial RateLimitEntity ToEntity(RateLimit limit);
}