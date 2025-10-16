using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class MuseumController : Controller
{
    private readonly IMuseumService _service;

    public MuseumController(IMuseumService museumService)
    {
        _service = museumService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<MuseumsDtoOut>>> GetMuseums([FromQuery] int? id, [FromQuery] string? museumName, [FromQuery] double? latitudeMin, [FromQuery] double? longitudeMin, [FromQuery] double? latitudeMax, [FromQuery] double? longitudeMax, [FromQuery] int? artifactId, [FromQuery] string? artifactName)
    {
        try
        {
            var museums = await _service.GetMuseums(id, museumName, latitudeMin, longitudeMin, latitudeMax, longitudeMax, artifactId, artifactName);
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

    [HttpPost]
    public async Task<ActionResult> AddMuseums([FromBody] List<MuseumsDtoIn> museums)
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

    [HttpPut]
    public async Task<ActionResult> UpdateMuseums([FromBody] List<MuseumsDtoIn> museums)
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