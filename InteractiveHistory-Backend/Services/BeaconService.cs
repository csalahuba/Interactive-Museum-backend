using System.Reflection.Metadata;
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

    private List<BeaconDto> parseToBeaconDto(List<Beacons> beacons)
    {
        var beaconDto = new List<BeaconDto>();

        foreach (var beacon in beacons)
        {
            beaconDto.Add(new BeaconDto
            {
                Id = beacon.Id,
                Museum = beacon.Museum.Id,
                UUID = beacon.UUID,
                Minor = beacon.Minor,
                Major = beacon.Major,
                TxPower = beacon.TxPower,
                PowerFromOneMeter = beacon.PowerFromOneMeter,
                Label = beacon.Label,
                CoordinateX = beacon.CoordinateX,
                CoordinateY = beacon.CoordinateY
            });
        }

        return beaconDto;
    }

    public async Task<List<BeaconDto>> GetBeacons(int? id, string? uuid, int? museumId, int? minor, int? major, string? label, int? txPower, int? powerFromOneMeter, double? coordinateX, double? coordinateY)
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

        if (uuid != null)
        {
            repo = repo.Where(b => b.UUID == uuid);
        }

        if (museumId != null)
        {
            repo = repo.Where(b => b.Museum.Id == museumId);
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

        if (txPower != null)
        {
            repo = repo.Where(b => b.TxPower == txPower);
        }

        if (powerFromOneMeter != null)
        {
            repo = repo.Where(b => b.PowerFromOneMeter == powerFromOneMeter);
        }

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any beacons!");
        }

        return await repo.Select(b => new BeaconDto
        {
            Id = b.Id,
            UUID = b.UUID,
            Museum = b.Museum.Id,
            Minor = b.Minor,
            Major = b.Major,
            Label = b.Label,
            TxPower = b.TxPower,
            PowerFromOneMeter = b.TxPower,
            CoordinateX = b.CoordinateX,
            CoordinateY = b.CoordinateY
        }).ToListAsync();
    }

    public async Task<List<BeaconDto>> AddBeacons(List<BeaconDto> beacons)
    {
        var beaconsToAdd = new List<Beacons>();
        var wrongBeacon = "";

        foreach (var beacon in beacons)
        {
            if (beacon == null)
            {
                _logger.LogWarning($"Can\'t add empty beacon!");
                wrongBeacon += $"Can\'t add empty beacon!\n";
                continue;
            }

            if (_repository.GetBeacons().Any(b => b.Id == beacon.Id && b.UUID == beacon.UUID && b.Minor == beacon.Minor && b.Major == beacon.Major))
            {
                _logger.LogWarning($"Beacon {beacon.UUID} id allreadry exists!");
                wrongBeacon += $"Beacon {beacon.UUID} id allreadry exists!\n";
                continue;
            }

            var museum = _repository.GetMuseums().FirstOrDefault(m => m.Id == beacon.Museum);
            if (museum == null)
            {
                _logger.LogWarning($"Museum {beacon.Museum} id doesn't exists!");
                wrongBeacon += $"Museum {beacon.Museum} id doesn't exists!\n";
                continue;
            }

            beaconsToAdd.Add(new Beacons
            {
                Id = beacon.Id,
                UUID = beacon.UUID,
                Museum = museum,
                Minor = beacon.Minor,
                Major = beacon.Major,
                Label = beacon.Label,
                TxPower = beacon.TxPower,
                PowerFromOneMeter = beacon.PowerFromOneMeter,
                CoordinateX = beacon.CoordinateX,
                CoordinateY = beacon.CoordinateY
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

        if (wrongBeacon != "")
        {
            throw new Exception(wrongBeacon);
        }

        return parseToBeaconDto(beaconsToAdd);
    }

    public async Task<List<BeaconDto>> UpdateBeacons(List<BeaconDto> beacons)
    {
        var beaconsToUpdate = new List<Beacons>();
        var wrongBeacon = "";

        foreach (var beacon in beacons)
        {
            if (beacon == null)
            {
                _logger.LogWarning($"Can\'t update empty beacon!");
                wrongBeacon += $"Can\'t update empty beacon!\n";
                continue;
            }

            var beaconFromDatabase = _repository.GetBeacons().Include(b => b.Museum).FirstOrDefault(b => b.Id == beacon.Id);

            if (beaconFromDatabase == null)
            {
                _logger.LogWarning($"Beacon {beacon.UUID} id doesn\'t exists!");
                wrongBeacon += $"Beacon {beacon.UUID} id doesn\'t exists!\n";
                continue;
            }

            beaconsToUpdate.Add(new Beacons
            {
                Id = beaconFromDatabase.Id,
                UUID = beaconFromDatabase.UUID,
                Museum = beaconFromDatabase.Museum,
                Minor = beaconFromDatabase.Minor,
                Major = beaconFromDatabase.Major,
                Label = beacon.Label,
                TxPower = beacon.TxPower,
                PowerFromOneMeter = beacon.PowerFromOneMeter,
                CoordinateX = beacon.CoordinateX,
                CoordinateY = beacon.CoordinateY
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

        if (wrongBeacon != "")
        {
            throw new Exception(wrongBeacon);
        }

        return parseToBeaconDto(beaconsToUpdate);
    }

    public async Task DeleteBeacons(List<BeaconDto> beacons)
    {
        var beaconsToDelete = new List<Beacons>();
        var wrongBeacon = "";

        foreach (var beacon in beacons)
        {
            var beaconFromDatabase = _repository.GetBeacons().First(b => b.Id == beacon.Id && b.UUID == beacon.UUID && b.Minor == beacon.Minor && b.Major == beacon.Major);

            if (beaconFromDatabase == null)
            {
                _logger.LogWarning($"Beacon can\'t be found: {beacon.UUID} id, {beacon.Minor} minor, {beacon.Major} major!");
                wrongBeacon += $"Beacon can\'t be found: {beacon.UUID} id, {beacon.Minor} minor, {beacon.Major} major!\n";
                continue;
            }

            beaconsToDelete.Add(beaconFromDatabase);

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

        if (wrongBeacon != "")
        {
            throw new Exception(wrongBeacon);
        }
    }
}