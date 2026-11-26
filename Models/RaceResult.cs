namespace F1_Webservice.Models;

public class RaceResult
{
    [System.Text.Json.Serialization.JsonIgnore]
    public int session_key { get; set; }
    public int driver_number { get; set; }
    public int? position { get; set; }
    public int? number_of_laps { get; set; }
    public bool? dnf { get; set; }
    public bool? dns { get; set; }
    public bool? dsq { get; set; }
}
