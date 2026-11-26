namespace F1_Webservice.Models;

public class DriverStanding
{
    [System.Text.Json.Serialization.JsonIgnore]
    public int session_key { get; set; }
    public int driver_number { get; set; }
    public int? position_current { get; set; }
    public decimal? points_current { get; set; }
}
