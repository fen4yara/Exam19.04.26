using Exam.Core;
using Exam.Models;
using Npgsql;

namespace Exam.Services;

public sealed class AuthService(IDbConnectionFactory db)
{
    public async Task<UserDto?> LoginAsync(string email, string password, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            return null;

        await using var conn = db.CreateConnection();
        await conn.OpenAsync(ct);

        const string sql = """
            SELECT id, email, full_name, role::text, password_hash
            FROM users
            WHERE lower(email) = lower(@email)
            LIMIT 1
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("email", email.Trim());

        await using var reader = await cmd.ExecuteReaderAsync(ct);
        if (!await reader.ReadAsync(ct))
            return null;

        var hash = reader.GetString(4);
        if (!PasswordHasher.Verify(password, hash))
            return null;

        return new UserDto(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2),
            reader.GetString(3));
    }
}
