using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class QuestionsController : Controller
{
    private readonly IQuestionsService _service;

    public QuestionsController(IQuestionsService questionsService)
    {
        _service = questionsService;
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BeaconDto>>> GetBeacons([FromQuery] int? id, [FromQuery] int? museum, [FromQuery] string? question, [FromQuery] string? label)
    {
        try
        {
            var questions = await _service.GetQuestions(id, museum, question, label);
            return Ok(questions);
        }
        catch (KeyNotFoundException)
        {
            return NoContent();
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<IEnumerable<QuestionaireDto>>> AddQuestions([FromBody] List<QuestionaireDto> questions)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The question list is invalid!");
        }

        try
        {
            var quesionsAdded = await _service.AddQuestions(questions);
            return Created("", quesionsAdded);
        }
        catch (ArgumentException argEx)
        {
            return BadRequest(argEx.Message);
        }
        catch (InvalidOperationException invOprEx)
        {
            return BadRequest(invOprEx.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<ActionResult<IEnumerable<QuestionaireDto>>> UpdateQuestions([FromBody] List<QuestionaireDto> questions)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The question list is invalid!");
        }

        try
        {
            var questionsUpdated = await _service.UpdateQuestions(questions);
            return Ok(questionsUpdated);
        }
        catch (ArgumentException argEx)
        {
            return BadRequest(argEx.Message);
        }
        catch (InvalidOperationException invOprEx)
        {
            return BadRequest(invOprEx.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ActionResult> DeleteQuestions([FromBody] List<int> questionIds)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The question list is invalid!");
        }

        try
        {
            await _service.DeleteQuestions(questionIds);
            return NoContent();
        }
        catch (ArgumentException argEx)
        {
            return NotFound(argEx.Message);
        }
        catch (InvalidOperationException invOprEx)
        {
            return BadRequest(invOprEx.Message);
        }
        catch (Exception ex)
        {
            return NotFound(ex.Message);
        }
    }
}