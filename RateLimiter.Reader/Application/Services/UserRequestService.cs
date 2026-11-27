using RateLimiter.Reader.Application.Abstractions;
using RateLimiter.Reader.Application.Exceptions;
using RateLimiter.Reader.Domain.Models;

namespace RateLimiter.Reader.Application.Services;

public sealed class UserRequestService : IUserRequestService
{
    private readonly IRateLimitStore _store;
    private readonly IRateLimitService _rateLimitService;

    public UserRequestService(IRateLimitStore store, IRateLimitService rateLimitService)
    {
        _store = store;
        _rateLimitService = rateLimitService;
    }

    public async Task HandleAsync(UserRequest request, CancellationToken ct)
    {
        var userId = request.UserId;
        var endpoint = request.Endpoint;

        if (await _store.IsBlockedAsync(userId, endpoint, ct))
        {
            throw new UserBlockedException();
        }

        var limit = _rateLimitService.GetAllLimits()
            .FirstOrDefault(l => l.Route == endpoint);

        if (limit is null)
        {
            return;
        }

        var count = await _store.IncrementRpmAsync(userId, endpoint, ct);

        if (count > limit.RequestsPerMinute)
        {
            await _store.BlockAsync(userId, endpoint, ct);
            throw new RateLimitExceededException();
        }
    }
}