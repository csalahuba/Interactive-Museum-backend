using Museum;
using Microsoft.EntityFrameworkCore;

public class ArtifactRepository : IArtifactRepository
{
    private readonly MuseumContext _context;

    public ArtifactRepository(MuseumContext context)
    {
        _context = context;
    }
}