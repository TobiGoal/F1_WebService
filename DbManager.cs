using MySqlConnector;

namespace F1_Webservice;

// Reads MySQL rows and returns them as JSON-friendly dictionaries.
public class DbManager(string connectionString)
{
    private async Task<List<Dictionary<string, object?>>> Read(string sql, int value)
    {
        await using var db = new MySqlConnection(connectionString);
        await db.OpenAsync();
        await using var command = new MySqlCommand(sql, db);
        command.Parameters.AddWithValue("@value", value);
        await using var reader = await command.ExecuteReaderAsync();
        var rows = new List<Dictionary<string, object?>>();
        while (await reader.ReadAsync())
        {
            var row = new Dictionary<string, object?>();
            for (int i = 0; i < reader.FieldCount; i++)
                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            rows.Add(row);
        }
        return rows;
    }

    public async Task<List<Dictionary<string, object?>>> GetRaces(int year)
    {
        var races = await Read("""
            SELECT session_key, race_name AS meeting_name, circuit AS circuit_short_name,
                   country AS country_name, race_date AS date_start
            FROM f1_races WHERE season=@value ORDER BY race_date, session_key
            """, year);
        for (int i = 0; i < races.Count; i++) races[i]["round"] = i + 1;
        return races;
    }

    public Task<List<Dictionary<string, object?>>> GetDrivers(int session) =>
        Read("SELECT * FROM f1_drivers WHERE session_key=@value ORDER BY driver_number", session);

    public Task<List<Dictionary<string, object?>>> GetResults(int session) =>
        Read("SELECT driver_number, position, laps AS number_of_laps, dnf, dns, dsq FROM f1_results WHERE session_key=@value ORDER BY position", session);

    public Task<List<Dictionary<string, object?>>> GetDriverStandings(int session) =>
        Read("SELECT driver_number, position AS position_current, points AS points_current FROM f1_driver_standings WHERE session_key=@value ORDER BY position", session);

    public Task<List<Dictionary<string, object?>>> GetTeamStandings(int session) =>
        Read("SELECT team_name, position AS position_current, points AS points_current FROM f1_team_standings WHERE session_key=@value ORDER BY position", session);

    public async Task<Dictionary<string, object?>?> GetLatestRace(int year)
    {
        var races = await Read("""
            SELECT session_key, race_name AS meeting_name FROM f1_races r
            WHERE season=@value AND EXISTS (SELECT 1 FROM f1_results WHERE session_key=r.session_key)
            ORDER BY race_date DESC, session_key DESC LIMIT 1
            """, year);
        return races.FirstOrDefault();
    }

    public async Task<Dictionary<string, object?>?> GetDriver(int session, int number)
    {
        var drivers = await GetDrivers(session);
        return drivers.FirstOrDefault(d => Convert.ToInt32(d["driver_number"]) == number);
    }

    // Circuit details are currently stored on each race, not in a separate tracks table.
    public async Task<Dictionary<string, object?>?> GetTrack(int session)
    {
        var tracks = await Read("SELECT circuit AS name, country FROM f1_races WHERE session_key=@value", session);
        return tracks.FirstOrDefault();
    }
}