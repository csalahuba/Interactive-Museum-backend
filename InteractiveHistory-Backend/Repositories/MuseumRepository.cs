using Museum;
using Microsoft.EntityFrameworkCore;

public class MuseumRepository : IMuseumRepository
{
    private readonly MuseumContext _context;
    private readonly ILogger<MuseumRepository> _logger;

    public MuseumRepository(MuseumContext context, ILogger<MuseumRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IQueryable<Museums> GetMuseums()
    {
        return _context.Museums;
    }

    public async Task AddMuseums(List<Museums> museums)
    {
        foreach (var museum in museums)
        {
            try
            {
                _context.Museums.Add(museum);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t add museum with {museum.Id} id");
                _context.Entry(museums).State = EntityState.Detached;
            }
        }
    }

    public async Task UpdateMuseums(List<Museums> museums)
    {
        foreach (var museum in museums)
        {
            try
            {
                _context.Museums.Update(museum);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t update museum with {museum.Id} id");
                _context.Entry(museums).State = EntityState.Detached;
            }
        }
    }

    public async Task DeleteMuseums(List<Museums> museums)
    {
        foreach (var museum in museums)
        {
            try
            {
                _context.Museums.Remove(museum);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t delete museum with {museum.Id} id");
                _context.Entry(museums).State = EntityState.Detached;
            }
        }
    }
}