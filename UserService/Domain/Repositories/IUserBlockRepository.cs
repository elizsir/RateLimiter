namespace UserService.Domain.Repositories;

public interface IUserBlockRepository
{
    Task<bool> IsBlockedAsync(string userId, string endpoint, CancellationToken cancellationToken);
}
