using Museum;
using Microsoft.EntityFrameworkCore;

public class ArtifactRepository : IArtifactRepository
{
    private readonly MuseumContext _context;
    private readonly ILogger<ArtifactRepository> _logger;

    public ArtifactRepository(MuseumContext context, ILogger<ArtifactRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IQueryable<Artifacts> GetArtifacts()
    {
        return _context.Artifacts;
    }

    public async Task AddArtifacts(List<Artifacts> artifacts)
    {
        foreach (var artifact in artifacts)
        {
            try
            {
                _context.Artifacts.Add(artifact);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t add artifact with {artifact.Id} id");
                _context.Entry(artifacts).State = EntityState.Detached;
            }
        }
    }

    public async Task UpdateArtifacts(List<Artifacts> artifacts)
    {
        foreach (var artifact in artifacts)
        {
            try
            {
                _context.Artifacts.Update(artifact);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t update artifact with {artifact.Id} id");
                _context.Entry(artifacts).State = EntityState.Detached;
            }
        }
    }

    public async Task DeleteArtifacts(List<Artifacts> artifacts)
    {
        foreach (var artifact in artifacts)
        {
            try
            {
                _context.Artifacts.Remove(artifact);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t delete artifact with {artifact.Id} id");
                _context.Entry(artifacts).State = EntityState.Detached;
            }
        }
    }
}