using Riok.Mapperly.Abstractions;
using UserService.Domain.Models;
using UserService.Infrastructure.Postgres.Entities;

namespace UserService.Infrastructure.Postgres.Mappers;

[Mapper]
public partial class UserEntityMapper
{
    public partial User ToDomain(UserEntity entity);
}