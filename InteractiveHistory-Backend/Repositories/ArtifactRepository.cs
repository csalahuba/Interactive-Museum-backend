using Museum;
using Microsoft.EntityFrameworkCore;

public class ArtifactRepository : IArtifactRepository
{
    private readonly MuseumContext _context;

    public ArtifactRepository(MuseumContext context)
    {
        _context = context;
    }

    public IQueryable<Artifacts> GetArtifacts()
    {
        return _context.Artifacts;
    }

    public IQueryable<Museums> GetMuseums()
    {
        return _context.Museums;
    }

    public IQueryable<Beacons> GetBeacons()
    {
        return _context.Beacons;
    }

    public async Task AddArtifacts(List<Artifacts> artifacts)
    {
        _context.Artifacts.AddRange(artifacts);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateArtifacts(List<Artifacts> artifacts)
    {
        _context.Artifacts.UpdateRange(artifacts);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteArtifacts(List<Artifacts> artifacts)
    {
        _context.Artifacts.RemoveRange(artifacts);
        await _context.SaveChangesAsync();
    }
}