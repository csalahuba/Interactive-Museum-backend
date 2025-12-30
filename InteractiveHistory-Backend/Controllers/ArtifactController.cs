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
    public async Task<ActionResult<IEnumerable<ArtifactsDtoOut>>> GetArtifacts([FromQuery] int? museumId, [FromQuery] int? artifactId, [FromQuery] string? museumName, [FromQuery] string? artifactName, [FromQuery] int? floor, [FromQuery] int? room, [FromQuery] List<string>? labels, [FromQuery] int? beacon)
    {
        try
        {
            var artifacts = await _service.GetArtifacts(museumId, artifactId, museumName, artifactName, floor, room, labels, beacon);
            return Ok(artifacts);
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

    [HttpPost("evaluate")]
    public async Task<ActionResult<IEnumerable<ArtifactProjectionDtoOut>>> GetEvaluatedArtifacts([FromBody] ArtifactProjectionDtoIn questionaireLabels)
    {
        try
        {
            var artifacts = await _service.GetEvaluatedArtifacts(questionaireLabels);
            return Ok(artifacts);
        }
        catch (ArgumentException)
        {
            return NoContent();
        }
    }

    [HttpPost]
    public async Task<ActionResult<IEnumerable<ArtifactsDtoOut>>> AddArtifacts([FromBody] List<ArtifactsDtoIn> artifacts)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The artifact list is invalid!");
        }

        try
        {
            var artifactsAdded = await _service.AddArtifact(artifacts);
            return Created("", artifactsAdded);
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
    public async Task<ActionResult<IEnumerable<ArtifactsDtoOut>>> UpdateArtifacts([FromBody] List<ArtifactsDtoIn> artifacts)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The artifact list is invalid!");
        }

        try
        {
            var artifactsUpdated = await _service.UpdateArtifact(artifacts);
            return Ok(artifactsUpdated);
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

    [HttpPut("move-between-museums")]
    public async Task<ActionResult> MoveArtifactBetweenMuseums([FromQuery] int artifactId, [FromQuery] int toMuseum, [FromBody] BeaconDto? beacon)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The beacon is invalid!");
        }

        try
        {
            await _service.MoveArtifactBetweenMuseums(artifactId, toMuseum, beacon);
            return Ok($"Artifact with {artifactId} id succesfully moved to museum with {toMuseum} id!");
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

    [HttpPut("move-inside-museum")]
    public async Task<ActionResult> MoveArtifactInsideMuseum([FromQuery] int artifactId, [FromQuery] int? toRoom, [FromQuery] int? toFloor, [FromBody] BeaconDto? beacon)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest("The beacon is invalid!");
        }

        try
        {
            await _service.MoveArtifactInsideMuseum(artifactId, toRoom, toFloor, beacon);
            return Ok($"Artifact with {artifactId} succesfully moved!");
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