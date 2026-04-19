using Microsoft.Extensions.Configuration;
using Npgsql;

namespace Exam.Services;

public sealed class DbConnectionFactory : IDbConnectionFactory
{
    private readonly string _connectionString;

    public DbConnectionFactory(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Строка подключения ConnectionStrings:Default не найдена.");
    }

    public NpgsqlConnection CreateConnection() => new NpgsqlConnection(_connectionString);
}
