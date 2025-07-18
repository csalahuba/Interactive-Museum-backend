using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class BeaconController : Controller
{
    private readonly IBeaconService _service;

    public BeaconController(IBeaconService beaconService)
    {
        _service = beaconService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<BeaconDto>>> GetBeacons([FromQuery] string? id, [FromQuery] int? minor, [FromQuery] int? major, [FromQuery] string? label, [FromQuery] int? txPower, [FromQuery] int? powerFromOneMeter)
    {
        try
        {
            var beacons = await _service.GetBeacons(id, minor, major, label, txPower, powerFromOneMeter);
            return Ok(beacons);
        }
        catch (KeyNotFoundException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult> AddBeacons([FromBody] List<BeaconDto> beacons)
    {
        try
        {
            await _service.AddBeacons(beacons);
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
    public async Task<ActionResult> UpdateBeacons([FromBody] List<BeaconDto> beacons)
    {
        try
        {
            await _service.UpdateBeacons(beacons);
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
    public async Task<ActionResult> DeleteBeacons([FromQuery] List<BeaconDto> beacons)
    {
        try
        {
            await _service.DeleteBeacons(beacons);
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