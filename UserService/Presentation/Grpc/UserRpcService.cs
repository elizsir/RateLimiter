using Grpc.Core;
using UserService.Application.Abstractions;
using UserService.Domain.Abstractions;
using UserService.Presentation.Mappers;

namespace UserService.Presentation.Grpc;

public class UserRpcService : UserService.UserServiceBase
{
    private readonly IUserService _userService;
    private readonly UserProtoMapper _mapper;

    public UserRpcService(IUserService userService, UserProtoMapper mapper)
    {
        _userService = userService;
        _mapper = mapper;
    }

    public override async Task<UserResponse> CreateUserAsync(
        CreateUserRequest request, ServerCallContext context)
    {
        var created = await _userService.CreateUserAsync(request, context.CancellationToken);
        return MapSuccess(created);
    }

    public override async Task<UserResponse> GetUserByIdAsync(
        GetUserByIdRequest request, ServerCallContext context)
    {
        var user = await _userService.GetUserByIdAsync(request.Id, context.CancellationToken);
        return MapSuccess(user);
    }

    public override async Task<UserResponse> GetUserByNameAsync(
        GetUserByNameRequest request, ServerCallContext context)
    {
        var user = await _userService.GetUserByNameAsync(
            request.Name, request.Surname, context.CancellationToken);
        return MapSuccess(user);
    }

    public override async Task<UserResponse> UpdateUserAsync(
        UpdateUserRequest request, ServerCallContext context)
    {
        var existing = await _userService.GetUserByIdAsync(
            request.Id, context.CancellationToken);

        var user = _mapper.Merge(request, existing);

        var saved = await _userService.UpdateUserAsync(user, context.CancellationToken);
        return MapSuccess(saved);
    }

    public override async Task<UserResponse> DeleteUserAsync(
        DeleteUserRequest request, ServerCallContext context)
    {
        await _userService.DeleteUserAsync(request.Id, context.CancellationToken);

        return new UserResponse
        {
            Success = true,
            Message = "User deleted"
        };
    }

    private UserResponse MapSuccess(IUser user) => new()
    {
        Success = true,
        Message = string.Empty,
        User = _mapper.ToMessage(user)
    };
}