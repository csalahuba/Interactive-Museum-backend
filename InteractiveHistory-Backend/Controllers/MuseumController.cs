using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MuseumController : Controller
{
    private readonly IMuseumService _service;

    public MuseumController(IMuseumService museumService)
    {
        _service = museumService;
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<MuseumsDto>>> GetMuseums([FromQuery] int? id)
    {
        try
        {
            var museums = await _service.GetMuseums(id);
            return Ok(museums);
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

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpGet("projections")]
    public async Task<ActionResult<IEnumerable<MuseumProjectionDto>>> GetMuseumProjec([FromQuery] int? id, [FromQuery] string? museumName, [FromQuery] double? latitudeMin, [FromQuery] double? longitudeMin, [FromQuery] double? latitudeMax, [FromQuery] double? longitudeMax)
    {
        try
        {
            var museums = await _service.GetMuseumProjections(id, museumName, latitudeMin, longitudeMin, latitudeMax, longitudeMax);
            return Ok(museums);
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
    public async Task<ActionResult> AddMuseums([FromBody] List<MuseumsDto> museums)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The museum list is invalid!");
        }

        try
        {
            var museumsAdded = await _service.AddMuseums(museums);
            return Created("", museumsAdded);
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
    public async Task<ActionResult> UpdateMuseums([FromBody] List<MuseumsDto> museums)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The museum list is invalid!");
        }

        try
        {
            var museumsUpdated = await _service.UpdateMuseums(museums);
            return Ok(museumsUpdated);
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
    public async Task<ActionResult> DeleteMuseums([FromQuery] List<int> museumIds)
    {
        try
        {
            await _service.DeleteMuseums(museumIds);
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