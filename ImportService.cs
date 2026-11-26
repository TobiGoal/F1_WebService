using MySqlConnector;
using F1_Webservice.Models;

namespace F1_Webservice;

public class ImportService(HttpClient api, string connectionString)
{
    public async Task ImportAsync(int year)
    {
        var meetings = await Download<Meeting>($"meetings?year={year}");
        var races = await Download<Race>($"sessions?year={year}&session_name=Race");
        await using var db = new MySqlConnection(connectionString);
        await db.OpenAsync();

        foreach (var race in races)
        {
            var name = meetings.Find(m => m.meeting_key == race.meeting_key)?.meeting_name;
            await Save(db, """
                INSERT INTO f1_races (session_key, season, race_name, circuit, country, race_date)
                VALUES (@p0, @p1, @p2, @p3, @p4, @p5)
                ON DUPLICATE KEY UPDATE season=@p1, race_name=@p2, circuit=@p3, country=@p4, race_date=@p5
                """, race.session_key, year, name, race.circuit_short_name, race.country_name, race.date_start);

            if (race.is_cancelled || race.date_end == null || race.date_end >= DateTimeOffset.UtcNow)
                continue;

            var drivers = await Download<Driver>($"drivers?session_key={race.session_key}");
            foreach (var item in drivers)
            {
                await Save(db, """
                    INSERT INTO f1_drivers (`session_key`, `driver_number`, `full_name`, `team_name`)
                    VALUES (@p0, @p1, @p2, @p3)
                    ON DUPLICATE KEY UPDATE `full_name`=@p2, `team_name`=@p3
                    """, race.session_key, item.driver_number, item.full_name, item.team_name);
            }

            var session_result = await Download<RaceResult>($"session_result?session_key={race.session_key}");
            foreach (var item in session_result)
            {
                await Save(db, """
                    INSERT INTO f1_results (`session_key`, `driver_number`, `position`, `laps`, `dnf`, `dns`, `dsq`)
                    VALUES (@p0, @p1, @p2, @p3, @p4, @p5, @p6)
                    ON DUPLICATE KEY UPDATE `position`=@p2, `laps`=@p3, `dnf`=@p4, `dns`=@p5, `dsq`=@p6
                    """, race.session_key, item.driver_number, item.position, item.number_of_laps, item.dnf, item.dns, item.dsq);
            }

            var championship_drivers = await Download<DriverStanding>($"championship_drivers?session_key={race.session_key}");
            foreach (var item in championship_drivers)
            {
                await Save(db, """
                    INSERT INTO f1_driver_standings (`session_key`, `driver_number`, `position`, `points`)
                    VALUES (@p0, @p1, @p2, @p3)
                    ON DUPLICATE KEY UPDATE `position`=@p2, `points`=@p3
                    """, race.session_key, item.driver_number, item.position_current, item.points_current);
            }

            var championship_teams = await Download<TeamStanding>($"championship_teams?session_key={race.session_key}");
            foreach (var item in championship_teams)
            {
                await Save(db, """
                    INSERT INTO f1_team_standings (`session_key`, `team_name`, `position`, `points`)
                    VALUES (@p0, @p1, @p2, @p3)
                    ON DUPLICATE KEY UPDATE `position`=@p2, `points`=@p3
                    """, race.session_key, item.team_name, item.position_current, item.points_current);
            }

            Console.WriteLine($"Saved {name} ({race.session_key})");
        }
        Console.WriteLine($"Import finished: {races.Count} races for {year}.");
    }

    private async Task<List<T>> Download<T>(string path)
    {
        // Slow down every request, not just requests that were rate-limited.
        await Task.Delay(TimeSpan.FromSeconds(2));

        for (int attempt = 1; attempt <= 4; attempt++)
        {
            using var response = await api.GetAsync(path);

            if (response.StatusCode == System.Net.HttpStatusCode.TooManyRequests && attempt < 4)
            {
                // Use the API's requested wait time, or one minute if none is provided.
                var retryAfter = response.Headers.RetryAfter;
                var wait = retryAfter?.Delta
                    ?? (retryAfter?.Date - DateTimeOffset.UtcNow)
                    ?? TimeSpan.FromSeconds(60);
                if (wait < TimeSpan.FromSeconds(2)) wait = TimeSpan.FromSeconds(2);

                Console.WriteLine($"OpenF1 rate limit: waiting {Math.Ceiling(wait.TotalSeconds)} seconds before retry {attempt}/3.");
                await Task.Delay(wait);
                continue;
            }

            response.EnsureSuccessStatusCode();
            var data = await response.Content.ReadFromJsonAsync<List<T>>()
                ?? throw new HttpRequestException($"Empty response: {path}");
            if (data.Count == 0) Console.WriteLine($"No data available: {path}");
            return data;
        }

        throw new HttpRequestException($"OpenF1 is still rate-limiting requests: {path}");
    }
    private static async Task Save(MySqlConnection db, string sql, params object?[] values)
    {
        await using var command = new MySqlCommand(sql, db);
        for (int i = 0; i < values.Length; i++)
            command.Parameters.AddWithValue($"@p{i}", values[i] ?? DBNull.Value);
        await command.ExecuteNonQueryAsync();
    }
}

