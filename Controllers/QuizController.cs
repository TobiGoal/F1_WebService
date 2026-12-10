using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MySqlConnector;
using F1_Webservice.Models;

namespace F1_Webservice.Controllers;

[ApiController]
[Route("api/quiz/users")]
public class QuizController(DbManager db) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<QuizUser>>> GetUsers()
    {
        var users = await db.GetQuizUsers();
        return Ok(users);
    }

    [HttpPost]
    public async Task<IActionResult> CreateUser([FromBody] CreateQuizUserRequest request)
    {
        // ApiController validates required fields, length and ranges before this method runs.
        try
        {
            var user = await db.SaveQuizUser(request.username.Trim(), request.saison!.Value, request.quiz_score);
            return StatusCode(StatusCodes.Status201Created, user);
        }
        catch (DbUpdateException error) when (error.InnerException is MySqlException { Number: 1062 })
        {
            return Conflict(new { error = "Dieser Benutzername ist bereits vergeben." });
        }
    }
}
