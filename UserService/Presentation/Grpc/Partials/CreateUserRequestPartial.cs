using UserService.Domain.Abstractions;

namespace UserService;

public partial class CreateUserRequest : IUser
{
    public int Id => 0;
}