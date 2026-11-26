using Microsoft.AspNetCore.Mvc;

namespace F1_Webservice.Controllers;

[ApiController]
[Route("api")]
public class F1Controller(DbManager db) : ControllerBase
{
    [HttpGet("/" )]
    public IActionResult Index() => Ok(new { message = "F1 service ready", url = "/api/seasons/2024" });

    [HttpGet("seasons/{year:int}")]
    public async Task<IActionResult> GetSeason(int year)
    {
        var races = await db.GetRaces(year);
        if (races.Count == 0) return NotFound(new { error = "No saved races for this year. Import it first." });
        return Ok(new { year, races });
    }

    [HttpGet("seasons/{year:int}/races/{round:int}")]
    public async Task<IActionResult> GetRace(int year, int round)
    {
        var races = await db.GetRaces(year);
        if (round < 1 || round > races.Count) return NotFound(new { error = "Race not found." });
        var race = races[round - 1];
        int session = Convert.ToInt32(race["session_key"]);
        race["drivers"] = await db.GetDrivers(session);
        race["results"] = await db.GetResults(session);
        return Ok(race);
    }

    [HttpGet("seasons/{year:int}/standings")]
    public async Task<IActionResult> GetStandings(int year)
    {
        var latest = await db.GetLatestRace(year);
        int session = latest == null ? -1 : Convert.ToInt32(latest["session_key"]);
        return Ok(new {
            year, standings_session = latest,
            drivers = await db.GetDrivers(session),
            driver_standings = await db.GetDriverStandings(session),
            team_standings = await db.GetTeamStandings(session)
        });
    }

    [HttpGet("drivers/{session:int}")]
    public async Task<IActionResult> GetDrivers(int session) => Ok(await db.GetDrivers(session));

    [HttpGet("drivers/{session:int}/{number:int}")]
    public async Task<IActionResult> GetDriver(int session, int number)
    {
        var driver = await db.GetDriver(session, number);
        return driver == null ? NotFound(new { error = "Driver not found." }) : Ok(driver);
    }

    [HttpGet("tracks/{session:int}")]
    public async Task<IActionResult> GetTrack(int session)
    {
        var track = await db.GetTrack(session);
        return track == null ? NotFound(new { error = "Track not found." }) : Ok(track);
    }
}
