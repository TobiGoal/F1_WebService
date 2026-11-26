namespace F1_Webservice.Models;

public class StoredRace
{
    public int session_key { get; set; }
    [System.Text.Json.Serialization.JsonIgnore]
    public int season { get; set; }
    public int round { get; set; }
    public string? meeting_name { get; set; }
    public string? circuit_short_name { get; set; }
    public string? country_name { get; set; }
    public string? date_start { get; set; }
    public List<Driver> drivers { get; set; } = [];
    public List<RaceResult> results { get; set; } = [];
}
