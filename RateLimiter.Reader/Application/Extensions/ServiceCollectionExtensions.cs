using RateLimiter.Reader.Application.Abstractions;
using RateLimiter.Reader.Application.Services;

namespace RateLimiter.Reader.Application.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddSingleton<RateLimitCache>();
        services.AddSingleton<IRateLimitService, RateLimitService>();
        services.AddSingleton<IUserRequestService, UserRequestService>();
        services.AddHostedService<RateLimitInitializer>();

        return services;
    }
}