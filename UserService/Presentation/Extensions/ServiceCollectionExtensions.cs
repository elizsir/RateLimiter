using FluentValidation;
using UserService.Application.Abstractions;
using UserService.Application.Caching;
using UserService.Application.Validators;
using UserService.Domain.Abstractions;
using UserService.Presentation.Interceptors;
using UserService.Presentation.Mappers;

namespace UserService.Presentation.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddMemoryCache();
        services.AddSingleton<IValidator<IUser>, UserValidator>();
        services.AddSingleton<IUserCache, UserMemoryCache>();
        services.AddSingleton<IUserService, Application.Services.UserService>();
        services.AddSingleton<IRateLimitCheckService, Application.Services.RateLimitCheckService>();
        return services;
    }

    public static IServiceCollection AddPresentation(this IServiceCollection services)
    {
        services.AddSingleton<UserProtoMapper>();
        services.AddGrpc(options =>
        {
            options.Interceptors.Add<ExceptionInterceptor>();
            options.Interceptors.Add<UserIdInterceptor>();
            options.Interceptors.Add<RateLimitInterceptor>();
        });
        return services;
    }
}