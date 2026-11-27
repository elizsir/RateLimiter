using Grpc.Core;
using Grpc.Core.Interceptors;
using UserService.Application.Abstractions;
using UserService.Presentation.Exceptions;

namespace UserService.Presentation.Interceptors;

public class RateLimitInterceptor(IRateLimitCheckService rateLimitCheckService) : Interceptor
{
    public override async Task<TResponse> UnaryServerHandler<TRequest, TResponse>(
        TRequest request,
        ServerCallContext context,
        UnaryServerMethod<TRequest, TResponse> continuation)
    {
        var userId = context.UserState["UserId"] as string
                     ?? throw new MissingUserIdException();

        var endpoint = EndpointName(context.Method);

        if (await rateLimitCheckService.IsBannedAsync(userId, endpoint, context.CancellationToken))
            throw new RateLimitExceededException(endpoint);

        return await continuation(request, context);
    }

    private static string EndpointName(string method)
    {
        var name = method.Split('/').Last();
        return name.EndsWith("Async") ? name[..^"Async".Length] : name;
    }
}