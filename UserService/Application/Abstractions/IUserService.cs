using UserService.Domain.Abstractions;

namespace UserService.Application.Abstractions;

public interface IUserService
{
    public Task<IUser> CreateUserAsync(IUser user, CancellationToken cancellationToken);
    
    public Task<IUser> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    
    public Task<IUser> GetUserByNameAsync(string name, string surname, CancellationToken cancellationToken);
    
    public Task<IUser> UpdateUserAsync(IUser user, CancellationToken cancellationToken);

    public Task DeleteUserAsync(int id, CancellationToken cancellationToken);
}