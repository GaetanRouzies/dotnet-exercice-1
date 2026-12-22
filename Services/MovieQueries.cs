using Dapper;
using Microsoft.Data.Sqlite;
using StreamingApi.Dtos;

namespace StreamingApi.Services;

/// <summary>Requêtes SQL sur les films avec Dapper.</summary>
public class MovieQueries(IConfiguration configuration)
{
    private SqliteConnection CreateConnection() => new(configuration.GetConnectionString("Default"));

    public async Task<IEnumerable<MovieListItem>> SearchAsync(string text)
    {
        const string sql = """
            SELECT m.Id, m.Title, m.ReleaseYear, m.DurationMinutes, COUNT(r.Id) AS ReviewCount
            FROM Movies m
            LEFT JOIN MovieReviews r ON r.MovieId = m.Id
            WHERE m.Title LIKE @Pattern
            GROUP BY m.Id, m.Title, m.ReleaseYear, m.DurationMinutes
            ORDER BY m.Title
            """;

        await using var connection = CreateConnection();
        return await connection.QueryAsync<MovieListItem>(sql, new { Pattern = $"%{text}%" });
    }

    public async Task<IEnumerable<MovieRankingItem>> GetRankingAsync()
    {
        const string sql = """
            SELECT m.Id, m.Title, COUNT(r.Id) AS ReviewCount, ROUND(AVG(r.Score), 2) AS AverageScore
            FROM Movies m
            LEFT JOIN MovieReviews r ON r.MovieId = m.Id
            GROUP BY m.Id, m.Title
            ORDER BY AverageScore DESC, m.Title
            """;

        await using var connection = CreateConnection();
        return await connection.QueryAsync<MovieRankingItem>(sql);
    }

    public async Task<bool> UpdateDurationAsync(int id, int durationMinutes)
    {
        const string sql = "UPDATE Movies SET DurationMinutes = @DurationMinutes WHERE Id = @Id";

        await using var connection = CreateConnection();
        var updatedRows = await connection.ExecuteAsync(sql, new { Id = id, DurationMinutes = durationMinutes });
        return updatedRows > 0;
    }
}
