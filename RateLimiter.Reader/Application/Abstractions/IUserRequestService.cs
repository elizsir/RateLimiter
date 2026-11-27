using RateLimiter.Reader.Domain.Models;

namespace RateLimiter.Reader.Application.Abstractions;

public interface IUserRequestService
{
    Task HandleAsync(UserRequest request, CancellationToken cancellationToken);
}
