using UserService.Domain.Abstractions;

namespace UserService.Application.Abstractions;

public interface IUserCache
{
    IUser? GetById(int id);

    void SetById(IUser user);

    Task<IUser[]> GetOrLoadByNameAsync(
        string name,
        string surname,
        Func<CancellationToken, Task<IUser[]>> load,
        CancellationToken cancellationToken);

    Task AddAsync(IUser user, CancellationToken cancellationToken);

    Task UpdateAsync(IUser previous, IUser current, CancellationToken cancellationToken);

    Task RemoveAsync(IUser user, CancellationToken cancellationToken);
}
