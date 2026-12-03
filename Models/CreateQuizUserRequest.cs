using System.ComponentModel.DataAnnotations;

namespace F1_Webservice.Models;

// Only these fields can be supplied by the caller; MySQL generates user_id.
public class CreateQuizUserRequest
{
    [Required, StringLength(50)]
    public string username { get; set; } = "";

    [Required, Range(1950, 9999)]
    public int? saison { get; set; }

    [Range(0, int.MaxValue)]
    public int quiz_score { get; set; } = 0;
}
