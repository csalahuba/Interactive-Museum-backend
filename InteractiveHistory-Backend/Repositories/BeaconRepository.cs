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

    public async Task AddBeacon(Beacons beacon)
    {
        _context.Beacons.Add(beacon);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateBeacon(Beacons beacon)
    {
        _context.Beacons.Update(beacon);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteBeacon(Beacons beacon)
    {
        _context.Beacons.Remove(beacon);
        await _context.SaveChangesAsync();
    }
}