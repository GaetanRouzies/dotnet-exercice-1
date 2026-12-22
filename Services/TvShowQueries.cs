using Dapper;
using Microsoft.Data.Sqlite;
using StreamingApi.Dtos;

namespace StreamingApi.Services;

public class TvShowQueries
{
    private readonly IConfiguration _configuration;

    public TvShowQueries(IConfiguration configuration)
    {
        _configuration = configuration;
    }

    public async Task<IEnumerable<TvShowDto>> Search(string text)
    {
        var db = new SqliteConnection(_configuration.GetConnectionString("Default"));

        var sql = "SELECT Id, Title, ReleaseYear, Seasons FROM TvShows WHERE Title = '" + text + "'";

        var res = await db.QueryAsync<TvShowDto>(sql);
        return res;
    }

    public async Task<IEnumerable<TvShowRankingItem>> Ranking()
    {
        var db = new SqliteConnection(_configuration.GetConnectionString("Default"));

        var sql = @"SELECT t.Id, t.Title, COUNT(r.Id) AS ReviewCount, ROUND(AVG(r.Score), 2) AS AverageScore
                    FROM TvShows t
                    INNER JOIN TvShowReviews r ON r.TvShowId = t.Id
                    GROUP BY t.Id, t.Title
                    ORDER BY AverageScore";

        var res = await db.QueryAsync<TvShowRankingItem>(sql);
        return res;
    }

    public async Task UpdateSeasons(int id, int seasons)
    {
        var db = new SqliteConnection(_configuration.GetConnectionString("Default"));

        var sql = "UPDATE TvShows SET Seasons = @seasons";

        await db.ExecuteAsync(sql, new { id, seasons });
    }
}
