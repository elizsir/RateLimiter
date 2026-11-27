using Grpc.Core;
using Google.Protobuf.WellKnownTypes;
using RateLimiter.Reader.Application.Abstractions;

namespace RateLimiter.Reader.Controllers;

public class ReaderController : Reader.ReaderBase
{
    private readonly IRateLimitService _rateLimitService;

    public ReaderController(IRateLimitService rateLimitService)
    {
        _rateLimitService = rateLimitService;
    }

    public override Task<PingResponse> Ping(PingRequest request, ServerCallContext context)
    {
        return Task.FromResult(new PingResponse
        {
            Status = "Alive"
        });
    }

    public override Task<GetAllLimitsResponse> GetAllLimits(
        Empty request, ServerCallContext context)
    {
        var response = new GetAllLimitsResponse();

        response.Limits.AddRange(
            _rateLimitService.GetAllLimits()
                .Select(l => new RateLimitDto
                {
                    Route = l.Route,
                    RequestsPerMinute = l.RequestsPerMinute
                }));

        return Task.FromResult(response);
    }
}