using Riok.Mapperly.Abstractions;
using UserService.Domain.Abstractions;
using UserService.Domain.Models;

namespace UserService.Presentation.Mappers;

[Mapper]
public partial class UserProtoMapper
{
    public partial UserMessage ToMessage(IUser user);
    
    public IUser Merge(UpdateUserRequest request, IUser existing) =>
        new User(request.Id, existing.Login, request.Password, request.Name, request.Surname, request.Age);
}