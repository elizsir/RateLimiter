using RateLimiter.Writer.Application.Abstractions;
using RateLimiter.Writer.Application.Services;
using RateLimiter.Writer.Presentation.Interceptors;
using RateLimiter.Writer.Presentation.Mappers;

namespace RateLimiter.Writer.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton<IRateLimitService, RateLimitService>();
        return services;
    }

    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<RateLimitProtoMapper>();
        services.AddGrpc(options => options.Interceptors.Add<ExceptionInterceptor>());
        services.AddGrpcReflection();
        return services;
    }
}