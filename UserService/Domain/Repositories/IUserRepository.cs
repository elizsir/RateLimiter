using UserService.Domain.Abstractions;

namespace UserService.Domain.Repositories;

public interface IUserRepository
{
    Task<IUser?> AddUserAsync(IUser user, CancellationToken cancellationToken);
    
    Task<IUser?> UpdateUserAsync(IUser user, CancellationToken cancellationToken);
    
    Task<IUser?> GetUserByIdAsync(int id, CancellationToken cancellationToken);
    
    Task<IUser[]> GetUsersByNameAsync(string name, string surname, CancellationToken cancellationToken);
    
    Task<IUser?> GetUserByLoginAsync(string login, CancellationToken cancellationToken);
    
    Task DeleteUserAsync(int id, CancellationToken cancellationToken);
}