namespace F1_Webservice.Models;

public class TeamStanding
{
    [System.Text.Json.Serialization.JsonIgnore]
    public int session_key { get; set; }
    public string team_name { get; set; } = "";
    public int? position_current { get; set; }
    public decimal? points_current { get; set; }
}
