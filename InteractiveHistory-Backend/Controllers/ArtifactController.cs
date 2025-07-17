using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class ArtifactController : Controller
{
    private readonly IArtifactService _service;

    public ArtifactController(IArtifactService artifactService)
    {
        _service = artifactService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArtifactsDtoOut>>> GetArtifacts([FromQuery] int? museumId, [FromQuery] int? artifactId, [FromQuery] string? museumName, [FromQuery] string? artifactName, [FromQuery] int? floor, [FromQuery] int? room, [FromQuery] List<string>? labels, [FromQuery] int? beaconId)
    {
        try
        {
            var artifacts = await _service.GetArtifacts(museumId, artifactId, museumName, artifactName, floor, room, labels, beaconId);
            return Ok(artifacts);
        }
        catch (KeyNotFoundException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult> AddArtifacts([FromBody] List<ArtifactsDtoIn> artifacts)
    {
        try
        {
            await _service.AddArtifact(artifacts);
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
    public async Task<ActionResult> UpdateArtifacts([FromBody] List<ArtifactsDtoIn> artifacts)
    {
        try
        {
            await _service.UpdateArtifact(artifacts);
            return Ok("Artifacts succesfully updated!");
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

    [HttpPut("MoveBetweenMuseums")]
    public async Task<ActionResult> MoveArtifactBetweenMuseums([FromQuery] int artifactId, [FromQuery] int toMuseum, [FromQuery] int? beaconId)
    {
        try
        {
            await _service.MoveArtifactBetweenMuseums(artifactId, toMuseum, beaconId);
            return Ok("Artifact succesfully moved to another museum!");
        }
        catch (ArgumentException argEx)
        {
            return BadRequest(argEx.Message);
        }
        catch (InvalidOperationException invOprEx)
        {
            return BadRequest(invOprEx.Message);
        }
    }

    [HttpPut("MoveInsideMuseum")]
    public async Task<ActionResult> MoveArtifactInsideMuseum([FromQuery] int artifactId, [FromQuery] int? toRoom, [FromQuery] int? toFloor, [FromQuery] int? beaconId)
    {
        try
        {
            await _service.MoveArtifactInsideMuseum(artifactId, toRoom, toFloor, beaconId);
            return Ok("Artifact succesfully moved inside the museum!");
        }
        catch (ArgumentException argEx)
        {
            return BadRequest(argEx.Message);
        }
        catch (InvalidOperationException invOprEx)
        {
            return BadRequest(invOprEx.Message);
        }
    }

    [HttpDelete]
    public async Task<ActionResult> DeleteArtifacts([FromQuery] List<int> artifactIds)
    {
        try
        {
            await _service.DeleteArtifact(artifactIds);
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