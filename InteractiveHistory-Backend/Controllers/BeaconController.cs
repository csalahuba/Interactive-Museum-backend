using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class BeaconController : Controller
{
    private readonly IBeaconService _service;

    public BeaconController(IBeaconService beaconService)
    {
        _service = beaconService;
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<BeaconDto>>> GetBeacons([FromQuery] int? id, [FromQuery] string? uuid, [FromQuery] int? museumId, [FromQuery] int? minor, [FromQuery] int? major, [FromQuery] string? label, [FromQuery] int? txPower, [FromQuery] int? powerFromOneMeter, [FromQuery] double? coordinateX, [FromQuery] double? coordinateY)
    {
        try
        {
            var beacons = await _service.GetBeacons(id, uuid, museumId, minor, major, label, txPower, powerFromOneMeter, coordinateX, coordinateY);
            return Ok(beacons);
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
    public async Task<ActionResult<IEnumerable<BeaconDto>>> AddBeacons([FromBody] List<BeaconDto> beacons)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The beacon list is invalid!");
        }

        try
        {
            var beaconsAdded = await _service.AddBeacons(beacons);
            return Created("", beaconsAdded);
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
    public async Task<ActionResult<IEnumerable<BeaconDto>>> UpdateBeacons([FromBody] List<BeaconDto> beacons)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The beacon list is invalid!");
        }

        try
        {
            var beaconsUpdated = await _service.UpdateBeacons(beacons);
            return Ok(beaconsUpdated);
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
    public async Task<ActionResult> DeleteBeacons([FromBody] List<BeaconDto> beacons)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The beacon list is invalid!");
        }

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