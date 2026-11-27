using RateLimiter.Writer.Application.Abstractions;
using RateLimiter.Writer.Application.Exceptions;
using RateLimiter.Writer.Domain.Models;
using RateLimiter.Writer.Domain.Repositories;

namespace RateLimiter.Writer.Application.Services;

public class RateLimitService : IRateLimitService
{
    private readonly IRateLimitRepository _rateLimitRepository;
    
    public RateLimitService(IRateLimitRepository repository)
    {
        _rateLimitRepository = repository;
    }
    
    public async Task<RateLimit?> CreateLimitAsync(RateLimit limit, CancellationToken cancellationToken)
    {
        var oldRateLimit = await _rateLimitRepository.GetRateLimitByRouteAsync(limit.Route, cancellationToken);
        if (oldRateLimit != null)
        {
            throw new RateLimitAlreadyExistsException();
        }
        
        return await _rateLimitRepository.CreateLimitAsync(limit, cancellationToken);
    }

    public async Task<int?> GetLimitByRouteAsync(string route, CancellationToken cancellationToken)
    {
        var rateLimit = await _rateLimitRepository.GetRateLimitByRouteAsync(route, cancellationToken);
        if (rateLimit == null)
        {
            throw new RateLimitNotFoundException();
        }

        return rateLimit.RequestsPerMinute;
    }

    public async Task<RateLimit?> UpdateLimitAsync(RateLimit limit, CancellationToken cancellationToken)
    {
        var oldRateLimit = await _rateLimitRepository.GetRateLimitByRouteAsync(limit.Route, cancellationToken);
        if (oldRateLimit == null)
        {
            throw new RateLimitNotFoundException();
        }
        
        return await _rateLimitRepository.UpdateLimitAsync(limit, cancellationToken);
    }

    public async Task DeleteLimitAsync(string route, CancellationToken cancellationToken)
    {
        var oldRateLimit = await _rateLimitRepository.GetRateLimitByRouteAsync(route, cancellationToken);
        if (oldRateLimit == null)
        {
            throw new RateLimitNotFoundException();
        }
        
        await _rateLimitRepository.DeleteLimitAsync(route, cancellationToken);
    }
}