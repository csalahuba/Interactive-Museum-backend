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

    public async Task AddArtifact(Artifacts artifact)
    {
        _context.Artifacts.Add(artifact);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateArtifact(Artifacts artifact)
    {
        _context.Artifacts.Update(artifact);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteArtifact(Artifacts artifact)
    {
        _context.Artifacts.Remove(artifact);
        await _context.SaveChangesAsync();
    }
}