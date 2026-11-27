using Grpc.Core;
using RateLimiter.Writer.Application.Abstractions;
using RateLimiter.Writer.Presentation.Mappers;

namespace RateLimiter.Writer.Presentation.Grpc;

public class WriterRpcService : Writer.WriterBase
{
    private readonly IRateLimitService _rateLimitService;
    private readonly RateLimitProtoMapper _mapper;

    public WriterRpcService(IRateLimitService rateLimitService, RateLimitProtoMapper mapper)
    {
        _rateLimitService = rateLimitService;
        _mapper = mapper;
    }

    public override async Task<CreateLimitResponse> CreateLimitAsync(
        CreateLimitRequest request, ServerCallContext context)
    {
        var limit = _mapper.ToDomain(request);
        var created = await _rateLimitService.CreateLimitAsync(limit, context.CancellationToken);
        return _mapper.ToCreateResponse(created!);
    }

    public override async Task<GetLimitByRouteResponse> GetLimitByRouteAsync(
        GetLimitByRouteRequest request, ServerCallContext context)
    {
        var rpm = await _rateLimitService.GetLimitByRouteAsync(request.Route, context.CancellationToken);
        return new GetLimitByRouteResponse { RequestsPerMinute = rpm ?? 0 };
    }

    public override async Task<UpdateLimitResponse> UpdateLimitAsync(
        UpdateLimitRequest request, ServerCallContext context)
    {
        var limit = _mapper.ToDomain(request);
        var updated = await _rateLimitService.UpdateLimitAsync(limit, context.CancellationToken);
        return _mapper.ToUpdateResponse(updated!);
    }

    public override async Task<DeleteLimitResponse> DeleteLimitAsync(
        DeleteLimitRequest request, ServerCallContext context)
    {
        await _rateLimitService.DeleteLimitAsync(request.Route, context.CancellationToken);
        return new DeleteLimitResponse();
    }
}