namespace UserService.Application.Exceptions;

public class UserAlreadyExistsException() : Exception("User with this login already exists");