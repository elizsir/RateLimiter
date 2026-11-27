using UserService.Domain.Abstractions;

namespace UserService;

public partial class UpdateUserRequest : IUser
{
    public string Login => string.Empty;
}