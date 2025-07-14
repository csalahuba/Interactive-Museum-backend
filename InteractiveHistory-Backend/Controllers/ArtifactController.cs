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
}