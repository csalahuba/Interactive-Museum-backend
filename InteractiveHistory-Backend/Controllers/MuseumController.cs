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
    public async Task<ActionResult<IEnumerable<BeaconDto>>> GetMuseums([FromQuery] int? id, [FromQuery] string? museumName, [FromQuery] int? latitude, [FromQuery] int? longitude, [FromQuery] int? artifactId, [FromQuery] string? artifactName)
    {
        try
        {
            var beacons = await _service.GetMuseums(id, museumName, latitude, longitude, artifactId, artifactName);
            return Ok(beacons);
        }
        catch (KeyNotFoundException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult> AddMuseums([FromBody] List<MuseumsDtoIn> museums)
    {
        try
        {
            await _service.AddMuseums(museums);
            return Created();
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
        try
        {
            await _service.UpdateMuseums(museums);
            return Ok("Beacons succesfully updated!");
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