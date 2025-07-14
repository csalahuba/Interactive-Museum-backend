using Museum;
using Microsoft.EntityFrameworkCore;

public class BeaconRepository : IBeaconRepository
{
    private readonly MuseumContext _context;
    private readonly ILogger<BeaconRepository> _logger;

    public BeaconRepository(MuseumContext context, ILogger<BeaconRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public IQueryable<Beacons> GetBeacons()
    {
        return _context.Beacons;
    }

    public async Task AddBeacons(List<Beacons> beacons)
    {
        foreach (var beacon in beacons)
        {
            try
            {
                _context.Beacons.Add(beacon);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t add beacon with {beacon.Id} id");
                _context.Entry(beacons).State = EntityState.Detached;
            }
        }
    }

    public async Task UpdateBeacons(List<Beacons> beacons)
    {
        foreach (var beacon in beacons)
        {
            try
            {
                _context.Beacons.Update(beacon);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t update beacon with {beacon.Id} id");
                _context.Entry(beacons).State = EntityState.Detached;
            }
        }
    }

    public async Task DeleteBeacons(List<Beacons> beacons)
    {
        foreach (var beacon in beacons)
        {
            try
            {
                _context.Beacons.Remove(beacon);
                await _context.SaveChangesAsync();
            }
            catch (Exception)
            {
                _logger.LogWarning($"Can\'t delete beacon with {beacon.Id} id");
                _context.Entry(beacons).State = EntityState.Detached;
            }    
        }
    }
}