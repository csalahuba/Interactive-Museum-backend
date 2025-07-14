using Microsoft.EntityFrameworkCore;

public class ArtifactService : IArtifactService
{
    public readonly IArtifactRepository _repository;

    public ArtifactService(IArtifactRepository artifactRepository)
    {
        _repository = artifactRepository;
    }
}