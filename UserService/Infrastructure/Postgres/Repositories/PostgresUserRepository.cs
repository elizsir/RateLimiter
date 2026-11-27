using Dapper;
using UserService.Domain.Abstractions;
using UserService.Domain.Repositories;
using UserService.Infrastructure.Postgres.Entities;
using UserService.Infrastructure.Postgres.Mappers;

namespace UserService.Infrastructure.Postgres.Repositories;

public class PostgresUserRepository : IUserRepository
{
    private readonly DapperContext _dapperContext;
    private readonly UserEntityMapper _mapper;

    public PostgresUserRepository(DapperContext dapperContext, UserEntityMapper mapper)
    {
        _dapperContext = dapperContext;
        _mapper = mapper;
    }

    public async Task<IUser?> AddUserAsync(IUser user, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_login", user.Login);
        parameters.Add("p_password", user.Password);
        parameters.Add("p_name", user.Name);
        parameters.Add("p_surname", user.Surname);
        parameters.Add("p_age", user.Age);

        using var connection = _dapperContext.CreateConnection();
        var command = new CommandDefinition(
            SqlQueries.CreateUser, parameters, cancellationToken: cancellationToken);

        var entity = await connection.QuerySingleOrDefaultAsync<UserEntity>(command);
        return entity is null ? null : _mapper.ToDomain(entity);
    }

    public async Task<IUser?> UpdateUserAsync(IUser user, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_id", user.Id);
        parameters.Add("p_password", user.Password);
        parameters.Add("p_name", user.Name);
        parameters.Add("p_surname", user.Surname);
        parameters.Add("p_age", user.Age);

        using var connection = _dapperContext.CreateConnection();
        var command = new CommandDefinition(
            SqlQueries.UpdateUser, parameters, cancellationToken: cancellationToken);

        var entity = await connection.QuerySingleOrDefaultAsync<UserEntity>(command);
        return entity is null ? null : _mapper.ToDomain(entity);
    }

    public async Task<IUser?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_id", id);

        using var connection = _dapperContext.CreateConnection();
        var command = new CommandDefinition(
            SqlQueries.GetUserById, parameters, cancellationToken: cancellationToken);

        var entity = await connection.QuerySingleOrDefaultAsync<UserEntity>(command);
        return entity is null ? null : _mapper.ToDomain(entity);
    }

    public async Task<IUser[]> GetUsersByNameAsync(string name, string surname, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_name", name);
        parameters.Add("p_surname", surname);

        using var connection = _dapperContext.CreateConnection();
        var command = new CommandDefinition(
            SqlQueries.GetUserByName, parameters, cancellationToken: cancellationToken);

        var entities = await connection.QueryAsync<UserEntity>(command);
        return entities.Select(entity => _mapper.ToDomain(entity)).ToArray();
    }

    public async Task<IUser?> GetUserByLoginAsync(string login, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_login", login);

        using var connection = _dapperContext.CreateConnection();
        var command = new CommandDefinition(
            SqlQueries.GetUserByLogin, parameters, cancellationToken: cancellationToken);

        var entity = await connection.QueryFirstOrDefaultAsync<UserEntity>(command);
        return entity is null ? null : _mapper.ToDomain(entity);
    }

    public async Task DeleteUserAsync(int id, CancellationToken cancellationToken)
    {
        var parameters = new DynamicParameters();
        parameters.Add("p_id", id);

        using var connection = _dapperContext.CreateConnection();
        var command = new CommandDefinition(
            SqlQueries.DeleteUser, parameters, cancellationToken: cancellationToken);

        await connection.ExecuteAsync(command);
    }
}
