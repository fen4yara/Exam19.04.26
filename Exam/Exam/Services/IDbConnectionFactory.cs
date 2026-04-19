using Npgsql;

namespace Exam.Services;

public interface IDbConnectionFactory
{
    NpgsqlConnection CreateConnection();
}
