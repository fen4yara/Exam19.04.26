using Exam.Models;
using Npgsql;
using NpgsqlTypes;

namespace Exam.Services;

public sealed class ServiceRepository(IDbConnectionFactory db)
{
    public async Task<int> CountAsync(ServiceQuery query, CancellationToken ct = default)
    {
        await using var conn = db.CreateConnection();
        await conn.OpenAsync(ct);
        await using var cmd = new NpgsqlCommand(
            $"""
            SELECT count(*)::int
            FROM services s
            JOIN collections c ON c.id = s.collection_id
            {BuildWhereClause()}
            """,
            conn);
        AddFilterParameters(cmd, query);
        var o = await cmd.ExecuteScalarAsync(ct);
        return Convert.ToInt32(o);
    }

    public async Task<IReadOnlyList<ServiceListItem>> GetPageAsync(
        int page,
        int pageSize,
        bool sortAscending,
        ServiceQuery query,
        CancellationToken ct = default)
    {
        if (page < 1) page = 1;
        var offset = (page - 1) * pageSize;
        var order = sortAscending ? "ASC" : "DESC";

        await using var conn = db.CreateConnection();
        await conn.OpenAsync(ct);

        var sql = $"""
            SELECT s.id, s.name, s.description, c.name, s.price, s.duration_minutes,
                   s.is_holiday_related, s.is_cosplay_related, s.photo_file_name, s.last_modified_at
            FROM services s
            JOIN collections c ON c.id = s.collection_id
            {BuildWhereClause()}
            ORDER BY lower(s.name) {order}
            OFFSET @off LIMIT @lim
            """;

        await using var cmd = new NpgsqlCommand(sql, conn);
        AddFilterParameters(cmd, query);
        var pOff = new NpgsqlParameter("off", NpgsqlDbType.Integer) { Value = offset };
        var pLim = new NpgsqlParameter("lim", NpgsqlDbType.Integer) { Value = pageSize };
        cmd.Parameters.Add(pOff);
        cmd.Parameters.Add(pLim);

        var list = new List<ServiceListItem>();
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        while (await reader.ReadAsync(ct))
        {
            var item = new ServiceListItem
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Description = reader.IsDBNull(2) ? null : reader.GetString(2),
                CollectionName = reader.GetString(3),
                Price = reader.GetDecimal(4),
                DurationMinutes = reader.GetInt32(5),
                IsHolidayRelated = reader.GetBoolean(6),
                IsCosplayRelated = reader.GetBoolean(7),
                PhotoFileName = reader.IsDBNull(8) ? null : reader.GetString(8),
                LastModifiedAt = reader.GetFieldValue<DateTimeOffset>(9)
            };
            list.Add(item);
        }

        return list;
    }

    private static string BuildWhereClause() =>
        """
        WHERE
          (
            (@tab = 0 AND s.is_cosplay_related = FALSE)
            OR (@tab = 1 AND s.is_cosplay_related = TRUE)
          )
          AND (NOT @use_search OR s.name ILIKE @pat OR COALESCE(s.description, '') ILIKE @pat)
          AND (NOT @use_coll OR c.name = @coll)
        """;

    private static void AddFilterParameters(NpgsqlCommand cmd, ServiceQuery q)
    {
        var tab = q.TabIndex is >= 0 and <= 1 ? q.TabIndex : 0;
        cmd.Parameters.AddWithValue("tab", tab);

        var useSearch = !string.IsNullOrWhiteSpace(q.SearchNeedle);
        cmd.Parameters.AddWithValue("use_search", useSearch);
        cmd.Parameters.AddWithValue("pat", useSearch ? $"%{q.SearchNeedle!.Trim()}%" : "");

        var useColl = !string.IsNullOrWhiteSpace(q.CollectionNameExact);
        cmd.Parameters.AddWithValue("use_coll", useColl);
        cmd.Parameters.AddWithValue("coll", useColl ? q.CollectionNameExact!.Trim() : "");
    }

    public async Task<IReadOnlyList<CollectionItemDto>> GetCollectionsAsync(CancellationToken ct = default)
    {
        await using var conn = db.CreateConnection();
        await conn.OpenAsync(ct);
        await using var cmd = new NpgsqlCommand(
            "SELECT id, name FROM collections ORDER BY name", conn);
        await using var reader = await cmd.ExecuteReaderAsync(ct);
        var list = new List<CollectionItemDto>();
        while (await reader.ReadAsync(ct))
            list.Add(new CollectionItemDto(reader.GetInt32(0), reader.GetString(1)));
        return list;
    }

    public async Task InsertAsync(
        string name,
        string? description,
        int collectionId,
        decimal price,
        int durationMinutes,
        bool holiday,
        bool cosplay,
        string? photoFileName,
        CancellationToken ct = default)
    {
        await using var conn = db.CreateConnection();
        await conn.OpenAsync(ct);
        const string sql = """
            INSERT INTO services (name, description, collection_id, price, duration_minutes,
                is_holiday_related, is_cosplay_related, photo_file_name, last_modified_at)
            VALUES (@name, @desc, @cid, @price, @dur, @hol, @cos, @photo, NOW())
            """;
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("desc", (object?)description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("cid", collectionId);
        cmd.Parameters.AddWithValue("price", price);
        cmd.Parameters.AddWithValue("dur", durationMinutes);
        cmd.Parameters.AddWithValue("hol", holiday);
        cmd.Parameters.AddWithValue("cos", cosplay);
        cmd.Parameters.AddWithValue("photo", (object?)photoFileName ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }

    public async Task UpdateAsync(
        int id,
        string name,
        string? description,
        int collectionId,
        decimal price,
        int durationMinutes,
        bool holiday,
        bool cosplay,
        string? photoFileName,
        CancellationToken ct = default)
    {
        await using var conn = db.CreateConnection();
        await conn.OpenAsync(ct);
        const string sql = """
            UPDATE services
            SET name = @name,
                description = @desc,
                collection_id = @cid,
                price = @price,
                duration_minutes = @dur,
                is_holiday_related = @hol,
                is_cosplay_related = @cos,
                photo_file_name = @photo
            WHERE id = @id
            """;
        await using var cmd = new NpgsqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("id", id);
        cmd.Parameters.AddWithValue("name", name);
        cmd.Parameters.AddWithValue("desc", (object?)description ?? DBNull.Value);
        cmd.Parameters.AddWithValue("cid", collectionId);
        cmd.Parameters.AddWithValue("price", price);
        cmd.Parameters.AddWithValue("dur", durationMinutes);
        cmd.Parameters.AddWithValue("hol", holiday);
        cmd.Parameters.AddWithValue("cos", cosplay);
        cmd.Parameters.AddWithValue("photo", (object?)photoFileName ?? DBNull.Value);
        await cmd.ExecuteNonQueryAsync(ct);
    }
}
