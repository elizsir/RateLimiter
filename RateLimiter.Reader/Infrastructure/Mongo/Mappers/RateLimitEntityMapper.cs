using Riok.Mapperly.Abstractions;
using RateLimiter.Reader.Domain.Models;
using RateLimiter.Reader.Infrastructure.Mongo.Entities;

namespace RateLimiter.Reader.Infrastructure.Mongo.Mappers;

[Mapper]
public partial class RateLimitEntityMapper
{
    public partial RateLimit ToDomain(RateLimitEntity entity);
}
