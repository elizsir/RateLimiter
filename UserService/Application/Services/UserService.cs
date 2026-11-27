using FluentValidation;
using UserService.Application.Abstractions;
using UserService.Application.Exceptions;
using UserService.Domain.Abstractions;
using UserService.Domain.Repositories;

namespace UserService.Application.Services;

public class UserService : IUserService
{
    private readonly IUserRepository _userRepository;
    private readonly IValidator<IUser> _userValidator;
    private readonly IUserCache _userCache;

    public UserService(IUserRepository userRepository, IValidator<IUser> userValidator, IUserCache userCache)
    {
        _userRepository = userRepository;
        _userValidator = userValidator;
        _userCache = userCache;
    }
    
    public async Task<IUser> CreateUserAsync(IUser user, CancellationToken cancellationToken)
    {
        _userValidator.ValidateAndThrow(user);

        IUser? existingUser = await _userRepository.GetUserByLoginAsync(user.Login, cancellationToken);
        if (existingUser is not null)
        {
            throw new UserAlreadyExistsException();
        }

        IUser? createdUser = await _userRepository.AddUserAsync(user, cancellationToken);
        if (createdUser is null)
        {
            throw new FailedToCreateUserException();
        }

        await _userCache.AddAsync(createdUser, cancellationToken);
        return createdUser;
    }
    
    public async Task<IUser> GetUserByIdAsync(int id, CancellationToken cancellationToken)
    {
        var cached = _userCache.GetById(id);
        if (cached is not null)
        {
            return cached;
        }

        IUser? user = await _userRepository.GetUserByIdAsync(id, cancellationToken);
        if (user is null)
        {
            throw new UserNotFoundException();
        }

        _userCache.SetById(user);
        return user;
    }
    
    public async Task<IUser> GetUserByNameAsync(string name, string surname, CancellationToken cancellationToken)
    {
        var users = await _userCache.GetOrLoadByNameAsync(
            name,
            surname,
            ct => _userRepository.GetUsersByNameAsync(name, surname, ct),
            cancellationToken);

        if (users.Length == 0)
        {
            throw new UserNotFoundException();
        }

        return users[0];
    }
    
    public async Task<IUser> UpdateUserAsync(IUser user, CancellationToken cancellationToken)
    {
        _userValidator.ValidateAndThrow(user);

        IUser? existingUser = await _userRepository.GetUserByIdAsync(user.Id, cancellationToken);
        if (existingUser is null)
        {
            throw new UserNotFoundException();
        }

        IUser? result = await _userRepository.UpdateUserAsync(user, cancellationToken);
        if (result is null)
        {
            throw new FailedToUpdateUserException();
        }

        await _userCache.UpdateAsync(existingUser, result, cancellationToken);
        return result;
    }
    
    public async Task DeleteUserAsync(int id, CancellationToken cancellationToken)
    {
        IUser? existingUser = await _userRepository.GetUserByIdAsync(id, cancellationToken);
        if (existingUser is null)
        {
            throw new UserNotFoundException();
        }

        await _userRepository.DeleteUserAsync(id, cancellationToken);
        await _userCache.RemoveAsync(existingUser, cancellationToken);
    }
}