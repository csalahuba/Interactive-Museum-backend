using Museum;
using Microsoft.EntityFrameworkCore;

public class BeaconRepository : IBeaconRepository
{
    private readonly MuseumContext _context;

    public BeaconRepository(MuseumContext context)
    {
        _context = context;
    }
}