using Museum;
using Microsoft.EntityFrameworkCore;

public class MuseumRepository : IMuseumRepository
{
    private readonly MuseumContext _context;

    public MuseumRepository(MuseumContext context)
    {
        _context = context;
    }
}