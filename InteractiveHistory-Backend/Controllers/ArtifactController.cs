using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ArtifactController : Controller
{
    private readonly IArtifactService _service;

    public ArtifactController(IArtifactService artifactService)
    {
        _service = artifactService;
    }

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArtifactsDto>>> GetArtifacts([FromQuery] int? museumId, [FromQuery] int? artifactId, [FromQuery] string? museumName, [FromQuery] string? artifactName, [FromQuery] int? floor, [FromQuery] int? room, [FromQuery] List<string>? labels)
    {
        try
        {
            var artifacts = await _service.GetArtifacts(museumId, artifactId, museumName, artifactName, floor, room, labels);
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

    [Authorize(Roles = "Admin,Supervisor")]
    [HttpPost("evaluate")]
    public async Task<ActionResult<IEnumerable<ArtifactValuationDtoOut>>> GetEvaluatedArtifacts([FromBody] ArtifactValuationDtoIn questionaireLabels)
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

    [Authorize(Roles = "Admin")]
    [HttpPost]
    public async Task<ActionResult<IEnumerable<ArtifactsDto>>> AddArtifacts([FromBody] List<ArtifactsDto> artifacts)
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

    [Authorize(Roles = "Admin")]
    [HttpPut]
    public async Task<ActionResult<IEnumerable<ArtifactsDto>>> UpdateArtifacts([FromBody] List<ArtifactsDto> artifacts)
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

    [Authorize(Roles = "Admin")]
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