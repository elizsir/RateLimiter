using MongoDB.Driver;
using RateLimiter.Writer.Domain.Models;
using RateLimiter.Writer.Domain.Repositories;
using RateLimiter.Writer.Infrastructure.Mongo.Entities;
using RateLimiter.Writer.Infrastructure.Mongo.Mappers;

namespace RateLimiter.Writer.Infrastructure.Mongo.Repositories;

public class MongoRateLimitRepository : IRateLimitRepository
{
    private readonly MongoContext _mongoContext;
    private readonly RateLimitEntityMapper _mapper;

    public MongoRateLimitRepository(MongoContext mongoContext, RateLimitEntityMapper mapper)
    {
        _mongoContext = mongoContext;
        _mapper = mapper;
    }

    public async Task<RateLimit?> CreateLimitAsync(RateLimit limit, CancellationToken cancellationToken)
    {
        var entity = _mapper.ToEntity(limit);
        await _mongoContext.RateLimits.InsertOneAsync(entity, cancellationToken: cancellationToken);
        return _mapper.ToDomain(entity);
    }

    public async Task<RateLimit?> GetRateLimitByRouteAsync(string route, CancellationToken cancellationToken)
    {
        var entity = await _mongoContext.RateLimits.Find(x => x.Route == route)
                                                    .FirstOrDefaultAsync(cancellationToken);

        return entity is null ? null : _mapper.ToDomain(entity);
    }

    public async Task<RateLimit?> UpdateLimitAsync(RateLimit limit, CancellationToken cancellationToken)
    {
        var entity = _mapper.ToEntity(limit);
        var updated = await _mongoContext.RateLimits.FindOneAndReplaceAsync(
            x => x.Route == limit.Route,
            entity,
            new FindOneAndReplaceOptions<RateLimitEntity> { ReturnDocument = ReturnDocument.After },
            cancellationToken);

        return updated is null ? null : _mapper.ToDomain(updated);
    }

    public async Task DeleteLimitAsync(string route, CancellationToken cancellationToken)
    {
        await _mongoContext.RateLimits.DeleteOneAsync(x => x.Route == route, cancellationToken);
    }
}
