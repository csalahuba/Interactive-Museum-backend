using System.Data.Common;
using Microsoft.EntityFrameworkCore;

public class ArtifactService : IArtifactService
{
    public readonly IArtifactRepository _repository;
    public readonly ILogger<ArtifactService> _logger;

    public ArtifactService(IArtifactRepository artifactRepository, ILogger<ArtifactService> logger)
    {
        _repository = artifactRepository;
        _logger = logger;
    }

    public async Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels, int? beaconId)
    {
        var repo = _repository.GetArtifacts();

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any artifact!");
        }

        if (museumId != null)
        {
            repo = repo.Where(a => a.Museum.Id == museumId);
        }

        if (artifactId != null)
        {
            repo = repo.Where(a => a.Id == artifactId);
        }

        if (!string.IsNullOrEmpty(museumName))
        {
            repo = repo.Where(a => a.Museum.MuseumName.Contains(museumName));
        }

        if (!string.IsNullOrEmpty(artifactName))
        {
            repo = repo.Where(a => a.ArtifactName.Contains(artifactName));
        }

        if (floor != null)
        {
            repo = repo.Where(a => a.Floor == floor);
        }

        if (room != null)
        {
            repo = repo.Where(a => a.Room == room);
        }

        if (labels != null && labels.Any())
        {
            repo = repo.Where(a => a.Labels.Any(label => labels.Contains(label)));
        }

        if (beaconId != null)
        {
            repo = repo.Where(a => a.Beacon != null && a.Beacon.Id == beaconId);
        }

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any artifact!");
        }

        return await repo.Select(a => new ArtifactsDtoOut
        {
            Id = a.Id,
            Floor = a.Floor,
            Room = a.Room,
            ArtifactName = a.ArtifactName,
            ArtifactDescription = a.ArtifactDescription,
            ArtifactImages = a.ArtifactImages,
            Labels = a.Labels,
            Museum = new MuseumsDtoOut
            {
                Id = a.Museum.Id,
                MuseumName = a.Museum.MuseumName,
                MuseumDescription = a.Museum.MuseumDescription,
                MuseumImages = a.Museum.MuseumImages,
                Latitude = a.Museum.Latitude,
                Longitude = a.Museum.Longitude,
                Language = a.Museum.Language
            },
            Beacon = new BeaconsDtoOut
            {
                Id = a.Beacon != null ? a.Beacon.Id : null,
                Minor = a.Beacon != null ? a.Beacon.Minor : null,
                Major = a.Beacon != null ? a.Beacon.Major : null,
                Label = a.Beacon != null ? a.Beacon.Label : null
            },
            Language = a.Language

        }).ToListAsync();
    }

    public async Task AddArtifact(List<ArtifactsDtoIn> artifacts)
    {
        var artifactsToAdd = new List<Artifacts>();

        foreach (var artifact in artifacts)
        {
            if (artifact == null)
            {
                _logger.LogWarning($"Can\'t add empty artifact!");
                continue;
            }

            var museum = _repository.GetMuseums().FirstOrDefault(m => m.Id == artifact.MuseumId);
            var beacons = _repository.GetBeacons().FirstOrDefault(b => b.Id == artifact.BeaconId);

            if (beacons == null && artifact.BeaconId != null)
            {
                _logger.LogWarning($"Beacon not found: {artifact.BeaconId} id!");
                continue;
            }

            if (_repository.GetArtifacts().Any(a => a.Id == artifact.Id))
            {
                _logger.LogWarning($"Artifact {artifact.Id} id allreadry exists!");
                continue;
            }

            if (museum != null)
            {
                artifactsToAdd.Add(new Artifacts
                {
                    Id = artifact.Id,
                    Floor = artifact.Floor,
                    Room = artifact.Room,
                    ArtifactName = artifact.ArtifactName,
                    ArtifactDescription = artifact.ArtifactDescription,
                    ArtifactImages = artifact.ArtifactImages,
                    Labels = artifact.Labels,
                    Museum = museum,
                    Beacon = beacons != null ? beacons : null,
                    Language = artifact.Language
                });
            }
            else
            {
                _logger.LogWarning($"Museum not found: {artifact.MuseumId} id!");
            }
        }

        if (artifactsToAdd == null || !artifactsToAdd.Any())
        {
            throw new ArgumentException("Can\'t add any artifact!");
        }

        try
        {
            await _repository.AddArtifacts(artifactsToAdd);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the artifacts!");
            throw new InvalidOperationException("Couldn\'t save the artifacts!");
        }
    }

    public async Task UpdateArtifact(List<ArtifactsDtoIn> artifacts)
    {
        var artifactsToUpdate = new List<Artifacts>();

        foreach (var artifact in artifacts)
        {
            if (artifact == null)
            {
                _logger.LogWarning($"Can\'t update empty artifact!");
                continue;
            }

            var museum = _repository.GetMuseums().FirstOrDefault(m => m.Id == artifact.MuseumId);
            var beacons = _repository.GetBeacons().FirstOrDefault(b => b.Id == artifact.BeaconId);

            if (beacons == null && artifact.BeaconId != null)
            {
                _logger.LogWarning($"Beacon not found: {artifact.BeaconId} id!");
                continue;
            }

            if (!_repository.GetArtifacts().Any(a => a.Id == artifact.Id))
            {
                _logger.LogWarning($"Artifact {artifact.Id} id doesn\'t exists!");
                continue;
            }


            if (museum != null)
            {
                artifactsToUpdate.Add(new Artifacts
                {
                    Id = artifact.Id,
                    Floor = artifact.Floor,
                    Room = artifact.Room,
                    ArtifactName = artifact.ArtifactName,
                    ArtifactDescription = artifact.ArtifactDescription,
                    ArtifactImages = artifact.ArtifactImages,
                    Labels = artifact.Labels,
                    Museum = museum,
                    Beacon = beacons != null ? beacons : null,
                    Language = artifact.Language
                });

            }
            else
            {
                _logger.LogWarning($"Museum not found: {artifact.MuseumId}!");
            }
        }

        if (artifactsToUpdate == null || !artifactsToUpdate.Any())
        {
            throw new ArgumentException("Can\'t update any artifact!");
        }

        try
        {
            await _repository.UpdateArtifacts(artifactsToUpdate);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the artifacts!");
            throw new InvalidOperationException("Couldn\'t save the artifacts!");
        }
    }


    public async Task DeleteArtifact(List<int> artifactIds)
    {
        var artifactsToDelete = new List<Artifacts>();

        foreach (var artifactId in artifactIds)
        {
            var artifact = _repository.GetArtifacts().First(a => a.Id == artifactId);

            if (artifact == null)
            {
                _logger.LogWarning($"Artifact can\'t be found: {artifactId}!");
                continue;
            }

            artifactsToDelete.Add(artifact);

            if (artifactsToDelete == null || !artifactsToDelete.Any())
            {
                throw new ArgumentException("Can\'t delete any artifact!");
            }
        }

        try
        {
            await _repository.DeleteArtifacts(artifactsToDelete);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the artifacts!");
            throw new InvalidOperationException("Couldn\'t save the artifacts!");
        }
    }
}