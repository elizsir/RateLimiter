using System.Runtime.CompilerServices;
using MongoDB.Driver;
using RateLimiter.Reader.Domain.Models;
using RateLimiter.Reader.Domain.Repositories;
using RateLimiter.Reader.Infrastructure.Mongo.Entities;
using RateLimiter.Reader.Infrastructure.Mongo.Mappers;

namespace RateLimiter.Reader.Infrastructure.Mongo.Repositories;

public class MongoRateLimitRepository : IRateLimitRepository
{
    private static readonly PipelineDefinition<ChangeStreamDocument<RateLimitEntity>, ChangeStreamDocument<RateLimitEntity>> ChangePipeline =
        new EmptyPipelineDefinition<ChangeStreamDocument<RateLimitEntity>>()
            .Match(change =>
                change.OperationType == ChangeStreamOperationType.Insert ||
                change.OperationType == ChangeStreamOperationType.Update ||
                change.OperationType == ChangeStreamOperationType.Replace);

    private readonly MongoContext _mongoContext;
    private readonly RateLimitEntityMapper _mapper;

    public MongoRateLimitRepository(MongoContext mongoContext, RateLimitEntityMapper mapper)
    {
        _mongoContext = mongoContext;
        _mapper = mapper;
    }

    public async IAsyncEnumerable<RateLimit> LoadLimitsAsync(
        [EnumeratorCancellation] CancellationToken ct)
    {
        var options = new FindOptions<RateLimitEntity> { BatchSize = 1000 };
        using var cursor = await _mongoContext.RateLimits.FindAsync(
            Builders<RateLimitEntity>.Filter.Empty,
            options,
            ct);

        while (await cursor.MoveNextAsync(ct))
        {
            foreach (var entity in cursor.Current)
            {
                yield return _mapper.ToDomain(entity);
            }
        }
    }

    public async IAsyncEnumerable<RateLimit> WatchLimitsAsync(
        [EnumeratorCancellation] CancellationToken ct)
    {
        var options = new ChangeStreamOptions
        {
            FullDocument = ChangeStreamFullDocumentOption.UpdateLookup
        };

        using var cursor = await _mongoContext.RateLimits.WatchAsync(ChangePipeline, options, ct);

        while (await cursor.MoveNextAsync(ct))
        {
            foreach (var change in cursor.Current)
            {
                if (change.FullDocument is null)
                {
                    continue;
                }

                yield return _mapper.ToDomain(change.FullDocument);
            }
        }
    }
}
