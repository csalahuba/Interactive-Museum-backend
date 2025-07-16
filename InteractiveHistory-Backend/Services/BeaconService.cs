using Microsoft.EntityFrameworkCore;

public class BeaconService : IBeaconService
{
    public readonly IBeaconRepository _repository;
    public readonly ILogger<BeaconService> _logger;

    public BeaconService(IBeaconRepository beaconRepository, ILogger<BeaconService> logger)
    {
        _repository = beaconRepository;
        _logger = logger;
    }

    public async Task<List<BeaconDto>> GetBeacons(int? id, int? minor, int? major, string? label)
    {
        var repo = _repository.GetBeacons();

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any beacons!");
        }

        if (id != null)
        {
            repo = repo.Where(b => b.Id == id);
        }

        if (minor != null)
        {
            repo = repo.Where(b => b.Minor == minor);
        }

        if (major != null)
        {
            repo = repo.Where(b => b.Major == major);
        }

        if (!string.IsNullOrEmpty(label))
        {
            repo = repo.Where(b => b.Label == label);
        }

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any beacons!");
        }

        return await repo.Select(b => new BeaconDto
        {
            Id = b.Id,
            Minor = b.Minor,
            Major = b.Major,
            Label = b.Label
        }).ToListAsync();
    }

    public async Task AddBeacons(List<BeaconDto> beacons)
    {
        var beaconsToAdd = new List<Beacons>();

        foreach (var beacon in beacons)
        {
            if (beacon == null)
            {
                _logger.LogWarning($"Can\'t add empty beacon!");
                continue;
            }

            if (_repository.GetBeacons().Any(b => b.Id == beacon.Id))
            {
                _logger.LogWarning($"Beacon {beacon.Id} id allreadry exists!");
                continue;
            }

            beaconsToAdd.Add(new Beacons
            {
                Id = beacon.Id,
                Minor = beacon.Minor,
                Major = beacon.Major,
                Label = beacon.Label
            });
        }

        if (beaconsToAdd == null || !beaconsToAdd.Any())
        {
            throw new ArgumentException("Can\'t add any beacon!");
        }

        try
        {
            await _repository.AddBeacons(beaconsToAdd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the beacons!");
            throw new InvalidOperationException("Couldn\'t save the beacons!");
        }
    }

    public async Task UpdateBeacons(List<BeaconDto> beacons)
    {
        var beaconsToUpdate = new List<Beacons>();

        foreach (var beacon in beacons)
        {
            if (beacon == null)
            {
                _logger.LogWarning($"Can\'t update empty beacon!");
                continue;
            }

            if (!_repository.GetBeacons().Any(b => b.Id == beacon.Id))
            {
                _logger.LogWarning($"Beacon {beacon.Id} id doesn\'t exists!");
                continue;
            }


            beaconsToUpdate.Add(new Beacons
            {
                Id = beacon.Id,
                Minor = beacon.Minor,
                Major = beacon.Major,
                Label = beacon.Label
            });
        }

        if (beaconsToUpdate == null || !beaconsToUpdate.Any())
        {
            throw new ArgumentException("Can\'t update any artifact!");
        }

        try
        {
            await _repository.UpdateBeacons(beaconsToUpdate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the beacons!");
            throw new InvalidOperationException("Couldn\'t save the beacons!");
        }
    }

    public async Task DeleteBeacons(List<int> beaconIds)
    {
        var beaconsToDelete = new List<Beacons>();

        foreach (var beaconId in beaconIds)
        {
            var beacon = _repository.GetBeacons().First(b => b.Id == beaconId);

            if (beacon == null)
            {
                _logger.LogWarning($"Beacon can\'t be found: {beaconId}!");
                continue;
            }

            beaconsToDelete.Add(beacon);

            if (beaconsToDelete == null || !beaconsToDelete.Any())
            {
                throw new ArgumentException("Can\'t delete any beacon!");
            }
        }

        try
        {
            await _repository.DeleteBeacons(beaconsToDelete);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the beacons!");
            throw new InvalidOperationException("Couldn\'t save the beacons!");
        }
    }
}