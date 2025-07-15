using Museum;
using Microsoft.EntityFrameworkCore;

public class MuseumRepository : IMuseumRepository
{
    private readonly MuseumContext _context;

    public MuseumRepository(MuseumContext context)
    {
        _context = context;
    }

    public IQueryable<Museums> GetMuseums()
    {
        return _context.Museums;
    }

    public async Task AddMuseum(Museums museum)
    {
        _context.Museums.Add(museum);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateMuseum(Museums museum)
    {
        _context.Museums.Update(museum);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteMuseum(Museums museum)
    {
        _context.Museums.Remove(museum);
        await _context.SaveChangesAsync();
    }
}