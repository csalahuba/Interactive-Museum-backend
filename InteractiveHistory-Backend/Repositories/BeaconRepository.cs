using Museum;
using Microsoft.EntityFrameworkCore;

public class BeaconRepository : IBeaconRepository
{
    private readonly MuseumContext _context;

    public BeaconRepository(MuseumContext context)
    {
        _context = context;
    }

    public IQueryable<Beacons> GetBeacons()
    {
        return _context.Beacons;
    }

    public IQueryable<Artifacts> GetArtifacts()
    {
        return _context.Artifacts;
    }

    public IQueryable<Museums> GetMuseums()
    {
        return _context.Museums;
    }

    public async Task AddBeacons(List<Beacons> beacons)
    {
        foreach (var beacon in beacons)
        {
            _context.Beacons.Add(beacon);
        }
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBeacons(List<Beacons> beacons)
    {
        foreach (var beacon in beacons)
        {
            var existing = await _context.Beacons
                .Include(q => q.Museum)
                .FirstOrDefaultAsync(q => q.Id == beacon.Id);

            if (existing != null)
            {
                _context.Entry(existing).CurrentValues.SetValues(beacon);
            }
        }
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBeacons(List<Beacons> beacons)
    {
        foreach (var beacon in beacons)
        {
            _context.Beacons.Remove(beacon);
        }
        await _context.SaveChangesAsync();
    }
}