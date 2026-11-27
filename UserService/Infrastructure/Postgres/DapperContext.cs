using System.Data;
using Microsoft.Extensions.Options;
using Npgsql;

namespace UserService.Infrastructure.Postgres;

public class DapperContext
{
    private readonly string _connectionString;

    public DapperContext(IOptions<DatabaseSettings> options)
    {
        _connectionString = options.Value.Connection;
    }

    public IDbConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}