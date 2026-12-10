using Microsoft.EntityFrameworkCore;
using F1_Webservice.Models;

namespace F1_Webservice;

public class DbManager(F1DbContext db)
{
    public async Task<List<StoredRace>> GetRaces(int year)
    {
        var races = await db.Races.AsNoTracking()
            .Where(r => r.season == year)
            .OrderBy(r => r.date_start).ThenBy(r => r.session_key)
            .ToListAsync();
        for (int i = 0; i < races.Count; i++) races[i].round = i + 1;
        return races;
    }

    public Task<List<Driver>> GetDrivers(int session) =>
        db.Drivers.AsNoTracking().Where(d => d.session_key == session)
            .OrderBy(d => d.driver_number).ToListAsync();

    public Task<Driver?> GetDriver(int session, int number) =>
        db.Drivers.AsNoTracking()
            .FirstOrDefaultAsync(d => d.session_key == session && d.driver_number == number);

    public Task<List<RaceResult>> GetResults(int session) =>
        db.Results.AsNoTracking().Where(r => r.session_key == session)
            .OrderBy(r => r.position).ToListAsync();

    public Task<List<DriverStanding>> GetDriverStandings(int session) =>
        db.DriverStandings.AsNoTracking().Where(s => s.session_key == session)
            .OrderBy(s => s.position_current).ToListAsync();

    public Task<List<TeamStanding>> GetTeamStandings(int session) =>
        db.TeamStandings.AsNoTracking().Where(s => s.session_key == session)
            .OrderBy(s => s.position_current).ToListAsync();

    public Task<StoredRace?> GetLatestRace(int year) =>
        db.Races.AsNoTracking()
            .Where(r => r.season == year && db.Results.Any(result => result.session_key == r.session_key))
            .OrderByDescending(r => r.date_start).ThenByDescending(r => r.session_key)
            .FirstOrDefaultAsync();

    // Tracks are stored on race rows in the existing schema.
    public Task<Track?> GetTrack(int session) =>
        db.Races.AsNoTracking().Where(r => r.session_key == session)
            .Select(r => new Track { name = r.circuit_short_name, country = r.country_name })
            .FirstOrDefaultAsync();
    public async Task<QuizUser> SaveQuizUser(string username, int saison, int score)
    {
        var user = new QuizUser { username = username, saison = saison, quiz_score = score };
        db.QuizUsers.Add(user);
        await db.SaveChangesAsync();
        return user;
    }

    public Task<List<QuizUser>> GetQuizUsers() =>
        db.QuizUsers.AsNoTracking()
            .OrderByDescending(user => user.quiz_score)
            .ThenBy(user => user.username)
            .ToListAsync();
}
