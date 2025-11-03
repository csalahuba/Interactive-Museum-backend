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
        foreach (var artifact in artifacts)
        {
            var existing = await _context.Artifacts
                .Include(a => a.ArtifactName)
                .Include(a => a.ShortArtifactDescription)
                .Include(a => a.ArtifactDescription)
                .Include(a => a.Labels)
                .Include(a => a.Museum)
                .FirstOrDefaultAsync(a => a.Id == artifact.Id);

            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(artifact);

                existing.ArtifactName.Clear();
                if (artifact.ArtifactName != null)
                {
                    foreach (var name in artifact.ArtifactName)
                        existing.ArtifactName.Add(name);
                }


                existing.ArtifactDescription.Clear();
                if(artifact.ArtifactDescription != null)
                {
                    foreach (var desc in artifact.ArtifactDescription)
                        existing.ArtifactDescription.Add(desc);
                }


                existing.ShortArtifactDescription.Clear();
                if (artifact.ShortArtifactDescription != null)
                {
                    foreach (var shrDesc in artifact.ShortArtifactDescription)
                        existing.ShortArtifactDescription.Add(shrDesc);
                }


                existing.Labels.Clear();
                if(artifact.Labels != null)
                {
                    foreach (var lbl in artifact.Labels)
                        existing.Labels.Add(lbl);
                }
                
            }
        }
        await _context.SaveChangesAsync();
    }

    public async Task DeleteArtifacts(List<Artifacts> artifacts)
    {
        _context.Artifacts.RemoveRange(artifacts);
        await _context.SaveChangesAsync();
    }
}