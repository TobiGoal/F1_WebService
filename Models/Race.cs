namespace F1_Webservice.Models;

public class Race
{
    public int session_key { get; set; }
    public int meeting_key { get; set; }
    public string? date_start { get; set; }
    public DateTimeOffset? date_end { get; set; }
    public bool is_cancelled { get; set; }
    public string? location { get; set; }
    public string? circuit_short_name { get; set; }
    public string? country_name { get; set; }
}
