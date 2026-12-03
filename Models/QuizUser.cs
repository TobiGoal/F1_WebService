namespace F1_Webservice.Models;

public class QuizUser
{
    public int user_id { get; set; }
    public string username { get; set; } = "";
    public int saison { get; set; }
    public int? quiz_score { get; set; } = 0;
}
