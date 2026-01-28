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

    private static List<MuseumsDto> parseToMuseumDtoOut(List<Museums> museums)
    {
        var museumDtos = new List<MuseumsDto>();

        foreach (var museum in museums)
        {
            museumDtos.Add(new MuseumsDto
            {
                Id = museum.Id,
                MuseumName = museum.MuseumName,
                MuseumDescription = museum.MuseumDescription,
                MuseumImages = museum.MuseumImages,
                RoomNumbers = museum.RoomNumbers,
                NrOfFloors = museum.NrOfFloors,
                Latitude = museum.Latitude,
                Longitude = museum.Longitude,
                FloorPlan = museum.FloorPlan,
                FloorPlanWidth = museum.FloorPlanWidth,
                FloorPlanHeight = museum.FloorPlanHeight,
                FloorPlanWidthSvg = museum.FloorPlanWidthSvg,
                FloorPlanHeightSvg = museum.FloorPlanHeightSvg,
                FloorPlanRotation = (double)(museum.FloorPlanRotation != null ? museum.FloorPlanRotation : 0),
                isInteractive = museum.Beacons != null && museum.Beacons.Any() ? true : false
            });
        }

        return museumDtos;
    }

    public async Task<List<MuseumsDto>> GetMuseums(int? id)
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

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any museum!");
        }

        return await repo.Select(a => new MuseumsDto
        {
            Id = a.Id,
            MuseumName = a.MuseumName,
            MuseumDescription = a.MuseumDescription,
            MuseumImages = a.MuseumImages,
            RoomNumbers = a.RoomNumbers,
            NrOfFloors = a.NrOfFloors,
            Latitude = a.Latitude,
            Longitude = a.Longitude,
            FloorPlan = a.FloorPlan,
            FloorPlanWidth = a.FloorPlanWidth,
            FloorPlanHeight = a.FloorPlanHeight,
            FloorPlanWidthSvg = a.FloorPlanWidthSvg,
            FloorPlanHeightSvg = a.FloorPlanHeightSvg,
            FloorPlanRotation = (double)(a.FloorPlanRotation != null ? a.FloorPlanRotation : 0),
            isInteractive = a.Beacons != null && a.Beacons.Any() ? true : false
        }).AsNoTracking().ToListAsync();
    }

    public async Task<List<MuseumProjectionDto>> GetMuseumProjections(int? id, string? museumName, double? latitudeMin, double? longitudeMin, double? latitudeMax, double? longitudeMax)
    {
        var repo = _repository.GetMuseums().AsQueryable();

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

        if (longitudeMax != null && longitudeMin != null && longitudeMin <= longitudeMax)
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
            Longitude = a.Longitude,
            FloorPlanRotation = (double)(a.FloorPlanRotation != null ? a.FloorPlanRotation : 0)
        }).AsNoTracking().ToListAsync();
    }

    public async Task<List<MuseumsDto>> AddMuseums(List<MuseumsDto> museums)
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
                NrOfFloors = museum.NrOfFloors,
                Latitude = museum.Latitude,
                Longitude = museum.Longitude,
                Beacons = new List<Beacons>(),
                Artifacts = new List<Artifacts>(),
                Questionaire = new List<Questions>(),
                FloorPlan = museum.FloorPlan,
                FloorPlanWidth = museum.FloorPlanWidth,
                FloorPlanHeight = museum.FloorPlanHeight,
                FloorPlanWidthSvg = museum.FloorPlanWidthSvg,
                FloorPlanHeightSvg = museum.FloorPlanHeightSvg,
                FloorPlanRotation = museum.FloorPlanRotation,
                isInteractive = museum.isInteractive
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

    public async Task<List<MuseumsDto>> UpdateMuseums(List<MuseumsDto> museums)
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

            var beacons = _repository.GetBeacons().Where(b => b.Museum.Id == museum.Id).ToList();
            var artifacts = _repository.GetArtifacts().Where(a => a.Museum != null && a.Museum.Id == museum.Id).ToList();

            museumsToUpdate.Add(new Museums
            {
                Id = museum.Id,
                MuseumName = museum.MuseumName,
                MuseumDescription = museum.MuseumDescription,
                MuseumImages = museum.MuseumImages,
                RoomNumbers = museum.RoomNumbers,
                NrOfFloors = museum.NrOfFloors,
                Latitude = museum.Latitude,
                Longitude = museum.Longitude,
                Beacons = beacons,
                Artifacts = artifacts,
                FloorPlan = museum.FloorPlan,
                FloorPlanWidth = museum.FloorPlanWidth,
                FloorPlanHeight = museum.FloorPlanHeight,
                FloorPlanWidthSvg = museum.FloorPlanWidthSvg,
                FloorPlanHeightSvg = museum.FloorPlanHeightSvg,
                FloorPlanRotation = museum.FloorPlanRotation,
                isInteractive = museum.isInteractive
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
            _logger.LogError(ex, "Error while saving the museums!");
            throw new InvalidOperationException("Couldn\'t save the museums!\n" + ex);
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
        var quesionsToDelete = new List<Questions>();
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

            if (museum.Questionaire != null)
            {
                quesionsToDelete.AddRange(museum.Questionaire);
            }

            museumsToDelete.Add(museum);

            if (museumsToDelete == null || !museumsToDelete.Any())
            {
                throw new ArgumentException("Can\'t delete any museum!");
            }
        }

        try
        {
            await _repository.DeleteMuseums(museumsToDelete, beaconsToDelete, quesionsToDelete);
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