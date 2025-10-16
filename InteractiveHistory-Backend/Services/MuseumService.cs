using Microsoft.EntityFrameworkCore;

public class MuseumService : IMuseumService
{
    public readonly IMuseumRepository _repository;
    public readonly ILogger<MuseumService> _logger;

    public MuseumService(IMuseumRepository museumRepository, ILogger<MuseumService> logger)
    {
        _repository = museumRepository;
        _logger = logger;
    }

    private static List<MuseumsDtoOut> parseToMuseumDtoOut(List<Museums> museums)
    {
        var museumDtos = new List<MuseumsDtoOut>();

        foreach (var museum in museums)
        {
            museumDtos.Add(new MuseumsDtoOut
            {
                Id = museum.Id,
                MuseumName = museum.MuseumName,
                MuseumDescription = museum.MuseumDescription,
                MuseumImages = museum.MuseumImages,
                Latitude = museum.Latitude,
                Longitude = museum.Longitude,
                FloorPlan = museum.FloorPlan,
                FloorPlanWidth = museum.FloorPlanWidth,
                FloorPlanHeight = museum.FloorPlanHeight,
                FloorPlanWidthSvg = museum.FloorPlanWidthSvg,
                FloorPlanHeightSvg = museum.FloorPlanHeightSvg
            });
        }

        return museumDtos;
    }
    
    private static List<ArtifactsDtoOut> parseToArtifactDtoOut(List<Artifacts> artifacts, int id)
    {
        var artifactDto = new List<ArtifactsDtoOut>();

        foreach (var artifact in artifacts)
        {
            artifactDto.Add(new ArtifactsDtoOut
            {
                Id = artifact.Id,
                Floor = artifact.Floor,
                Room = artifact.Room,
                ArtifactName = artifact.ArtifactName,
                ShortArtifactDescription = artifact.ShortArtifactDescription,
                ArtifactDescription = artifact.ArtifactDescription,
                ArtifactImages = artifact.ArtifactImages,
                Labels = artifact.Labels,
                MuseumId = id,
                Beacon = artifact.Beacon != null ? new BeaconDto
                {
                    UUID = artifact.Beacon.UUID,
                    Major = artifact.Beacon.Major,
                    Minor = artifact.Beacon.Minor,
                    TxPower = artifact.Beacon.TxPower,
                    PowerFromOneMeter = artifact.Beacon.PowerFromOneMeter,
                    Label = artifact.Beacon.Label,
                    CoordinateX = artifact.Beacon.CoordinateX,
                    CoordinateY = artifact.Beacon.CoordinateY
                } : null
            });
        }

        return artifactDto;
    }

    public async Task<List<MuseumsDtoOut>> GetMuseums(int? id, string? museumName, double? latitudeMin, double? longitudeMin, double? latitudeMax, double? longitudeMax, int? artifactId, string? artifactName)
    {
        var repo = _repository.GetMuseums();

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any museums!");
        }

        if (id != null)
        {
            repo = repo.Where(m => m.Id == id);
        }

        if (latitudeMax != null && latitudeMin != null && latitudeMin <= latitudeMax)
        {
            repo = repo.Where(m => m.Latitude >= latitudeMin && m.Latitude <= latitudeMax);
        }

        if (longitudeMax != null && longitudeMin != null && longitudeMin <= longitudeMax)
        {
            repo = repo.Where(m => m.Longitude >= longitudeMin && m.Longitude <= longitudeMax);
        }

        if (!string.IsNullOrEmpty(museumName))
        {
            repo = repo.Where(m => m.MuseumName.Any(name => name.Text.ToLower().Contains(museumName.ToLower())));
        }

        if (artifactId != null)
        {
            var artifact = _repository.GetArtifacts().FirstOrDefault(a => a.Id == artifactId);

            if (artifact != null)
            {
                repo = repo.Where(m => m.Artifacts != null && m.Artifacts.Contains(artifact));
            }
        }

        if (!string.IsNullOrEmpty(artifactName))
        {
            var artifacts = _repository.GetArtifacts().Where(a => a.ArtifactName.Any(name => name.Text.Contains(artifactName)));

            if (artifacts.Any())
            {
                repo = repo.Where(m => m.Artifacts != null && m.Artifacts.Any(a => artifacts.Contains(a)));
            }
        }

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any museum!");
        }

        return await repo.Select(a => new MuseumsDtoOut
        {
            Id = a.Id,
            MuseumName = a.MuseumName,
            MuseumDescription = a.MuseumDescription,
            MuseumImages = a.MuseumImages,
            Latitude = a.Latitude,
            Longitude = a.Longitude,
            FloorPlan = a.FloorPlan,
            FloorPlanWidth = a.FloorPlanWidth,
            FloorPlanHeight = a.FloorPlanHeight,
            FloorPlanWidthSvg = a.FloorPlanWidthSvg,
            FloorPlanHeightSvg = a.FloorPlanHeightSvg
        }).ToListAsync();
    }

    public async Task<List<MuseumProjectionDto>> GetMuseumProjections(int? id, string? museumName, double? latitudeMin, double? longitudeMin, double? latitudeMax, double? longitudeMax)
    {
        var repo = _repository.GetMuseums();

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any museums!");
        }

        if (id != null)
        {
            repo = repo.Where(m => m.Id == id);
        }

        if (!string.IsNullOrEmpty(museumName))
        {
            repo = repo.Where(m => m.MuseumName.Any(name => name.Text.ToLower().Contains(museumName.ToLower())));
        }

        if (latitudeMax != null && latitudeMin != null && latitudeMin <= latitudeMax)
        {
            repo = repo.Where(m => m.Latitude >= latitudeMin && m.Latitude <= latitudeMax);
        }

        if (longitudeMax != null && longitudeMin != null && longitudeMin <= longitudeMax )
        {
            repo = repo.Where(m => m.Longitude >= longitudeMin && m.Longitude <= longitudeMax);
        }

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any museum!");
        }

        return await repo.Select(a => new MuseumProjectionDto
        {
            Id = a.Id,
            RoomNumbers = a.RoomNumbers,
            MuseumImages = a.MuseumImages != null && a.MuseumImages.Count != 0 ? a.MuseumImages[0] : null,
            Latitude = a.Latitude,
            Longitude = a.Longitude
        }).ToListAsync();
    }

    public async Task<List<MuseumsDtoOut>> AddMuseums(List<MuseumsDtoIn> museums)
    {
        var museumsToAdd = new List<Museums>();
        var wrongMuseums = "";

        foreach (var museum in museums)
        {
            if (museum == null)
            {
                _logger.LogWarning($"Can\'t add empty museum!");
                wrongMuseums += $"Can\'t update empty museum!\n";
                continue;
            }

            if (_repository.GetMuseums().Any(m => m.Id == museum.Id))
            {
                _logger.LogWarning($"Museum {museum.Id} id allready exists!");
                wrongMuseums += $"Museum {museum.Id} id allready exists!\n";
                continue;
            }

            museumsToAdd.Add(new Museums
            {
                Id = museum.Id,
                MuseumName = museum.MuseumName,
                MuseumDescription = museum.MuseumDescription,
                MuseumImages = museum.MuseumImages,
                RoomNumbers = museum.RoomNumbers,
                Latitude = museum.Latitude,
                Longitude = museum.Longitude,
                FloorPlan = museum.FloorPlan,
                FloorPlanWidth = museum.FloorPlanWidth,
                FloorPlanHeight = museum.FloorPlanHeight,
                FloorPlanWidthSvg = museum.FloorPlanWidthSvg,
                FloorPlanHeightSvg = museum.FloorPlanHeightSvg
            });
        }

        if (museumsToAdd == null || !museumsToAdd.Any())
        {
            throw new ArgumentException("Can\'t add any museum!");
        }

        try
        {
            await _repository.AddMuseums(museumsToAdd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the museums!");
            throw new InvalidOperationException("Couldn\'t save the museums!");
        }

        if (wrongMuseums != "")
        {
            throw new Exception(wrongMuseums);
        }

        return parseToMuseumDtoOut(museumsToAdd);
    }

    public async Task<List<MuseumsDtoOut>> UpdateMuseums(List<MuseumsDtoIn> museums)
    {
        var museumsToUpdate = new List<Museums>();
        var wrongMuseums = "";

        foreach (var museum in museums)
        {
            if (museum == null)
            {
                _logger.LogWarning($"Can\'t update empty museum!");
                wrongMuseums += $"Can\'t update empty museum!\n";
                continue;
            }

            museumsToUpdate.Add(new Museums
            {
                Id = museum.Id,
                MuseumName = museum.MuseumName,
                MuseumDescription = museum.MuseumDescription,
                MuseumImages = museum.MuseumImages,
                RoomNumbers = museum.RoomNumbers,
                Latitude = museum.Latitude,
                Longitude = museum.Longitude,
                FloorPlan = museum.FloorPlan,
                FloorPlanWidth = museum.FloorPlanWidth,
                FloorPlanHeight = museum.FloorPlanHeight,
                FloorPlanWidthSvg = museum.FloorPlanWidthSvg,
                FloorPlanHeightSvg = museum.FloorPlanHeightSvg
            });
        }

        if (museumsToUpdate == null || !museumsToUpdate.Any())
        {
            throw new ArgumentException("Can\'t update any artifact!");
        }

        try
        {
            await _repository.UpdateMuseums(museumsToUpdate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the beacons!");
            throw new InvalidOperationException("Couldn\'t save the beacons!");
        }

        if (wrongMuseums != "")
        {
            throw new Exception(wrongMuseums);
        }

        return parseToMuseumDtoOut(museumsToUpdate);
    }

    public async Task DeleteMuseums(List<int> museumIds)
    {
        var museumsToDelete = new List<Museums>();
        var beaconsToDelete = new List<Beacons>();
        var wrongMuseums = "";

        foreach (var museumId in museumIds)
        {
            var museum = _repository.GetMuseums().Include(m => m.Beacons).FirstOrDefault(b => b.Id == museumId);


            if (museum == null)
            {
                _logger.LogWarning($"Museum can\'t be found: {museumId}!");
                wrongMuseums += $"Museum can\'t be found: {museumId}!\n";
                continue;
            }

            if (museum.Beacons != null)
            {
                beaconsToDelete.AddRange(museum.Beacons);
            }

            museumsToDelete.Add(museum);

            if (museumsToDelete == null || !museumsToDelete.Any())
            {
                throw new ArgumentException("Can\'t delete any museum!");
            }
        }

        try
        {
            await _repository.DeleteMuseums(museumsToDelete, beaconsToDelete);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the museums!");
            throw new InvalidOperationException("Couldn\'t save the museums!");
        }

        if (wrongMuseums != "")
        {
            throw new Exception(wrongMuseums);
        }
    }
}