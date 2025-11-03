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

    private static List<ArtifactsDtoOut> parseToArtifactDtoOut(List<Artifacts> artifacts)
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
                ArtifactDescription = artifact.ArtifactDescription,
                ArtifactImages = artifact.ArtifactImages,
                Labels = artifact.Labels,
                MuseumId = artifact.Museum != null ? artifact.Museum.Id : null,
                CoordinateX = artifact.CoordinateX,
                CoordinateY = artifact.CoordinateY
            });
        }

        return artifactDto;
    }

    public async Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels)
    {
        var repo = _repository.GetArtifacts();

        if (repo == null || !repo.Any())
        {
            throw new KeyNotFoundException("Can\'t find any artifact!");
        }

        if (museumId != null)
        {
            repo = repo.Where(a => a.Museum != null && a.Museum.Id == museumId);
        }

        if (artifactId != null)
        {
            repo = repo.Where(a => a.Id == artifactId);
        }

        if (!string.IsNullOrEmpty(museumName))
        {
            repo = repo.Where(a => a.Museum != null && a.Museum.MuseumName.Any(name => name.Text.ToLower().Contains(museumName.ToLower())));
        }

        if (!string.IsNullOrEmpty(artifactName))
        {
            repo = repo.Where(a => a.ArtifactName.Any(name => name.Text.ToLower().Contains(artifactName.ToLower())));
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
            repo = repo.Where(a => a.Labels.Any(label => labels.Any(lab => lab.ToLower().Contains(label.Label.ToLower()))));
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
            MuseumId = a.Museum != null ? a.Museum.Id : null,
            CoordinateX = a.CoordinateX,
            CoordinateY = a.CoordinateY
        }).AsNoTracking().ToListAsync();
    }

    public async Task<List<ArtifactProjectionDtoOut>> GetEvaluatedArtifacts(ArtifactProjectionDtoIn questionaireWeights)
    {
        var artifacts = await _repository.GetArtifacts().Where(a => a.Museum != null && a.Museum.Id == questionaireWeights.museumId).ToListAsync();
        var evaluatedArtifacts = new List<ArtifactProjectionDtoOut>();

        foreach (var artifact in artifacts)
        {
            if (artifact == null)
            {
                continue;
            }

            double totalWeight = 0;

            foreach (var label in questionaireWeights.labels)
            {
                if (label == null)
                {
                    continue;
                }

                var artifactLabel = artifact.Labels.FirstOrDefault(l => l.Label == label.Label);

                if (artifactLabel != null)
                {
                    totalWeight += label.Weight * artifactLabel.Weight;
                }
            }

            evaluatedArtifacts.Add(new ArtifactProjectionDtoOut
            {
                ArtifactId = artifact.Id,
                ArtifactName = artifact.ArtifactName,
                Weight = totalWeight
            });
        }

        if (evaluatedArtifacts == null || !evaluatedArtifacts.Any())
        {
            throw new ArgumentException("Can't evaluate artifacts!");
        }

        return evaluatedArtifacts.OrderByDescending(a => a.Weight).ToList();
    }


    public async Task<List<ArtifactsDtoOut>> AddArtifact(List<ArtifactsDtoIn> artifacts)
    {
        var artifactsToAdd = new List<Artifacts>();
        string wrongArtifacts = "";

        foreach (var artifact in artifacts)
        {
            if (artifact == null)
            {
                _logger.LogWarning($"Can\'t add empty artifact!");
                wrongArtifacts += "Artifact is null!\n";
                continue;
            }


            var museum = _repository.GetMuseums().FirstOrDefault(m => artifact.MuseumId != null && m.Id == artifact.MuseumId);

            if (museum == null)
            {
                _logger.LogWarning($"Museum not found: {artifact.MuseumId} id!");
                wrongArtifacts += $"Museum not found: {artifact.MuseumId} id!\n";
                continue;
            }

            if (_repository.GetArtifacts().Any(a => a.Id == artifact.Id))
            {
                _logger.LogWarning($"Artifact {artifact.Id} id allreadry exists!");
                wrongArtifacts += $"Artifact {artifact.Id} id allreadry exists!\n";
                continue;
            }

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
                CoordinateX = artifact.CoordinateX,
                CoordinateY = artifact.CoordinateY
            });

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

        if (wrongArtifacts != "")
        {
            throw new Exception(wrongArtifacts);
        }

        return parseToArtifactDtoOut(artifactsToAdd);
    }

    public async Task<List<ArtifactsDtoOut>> UpdateArtifact(List<ArtifactsDtoIn> artifacts)
    {
        var artifactsToUpdate = new List<Artifacts>();
        string wrongArtifacts = "";

        foreach (var artifact in artifacts)
        {
            if (artifact == null)
            {
                _logger.LogWarning($"Can\'t update empty artifact!");
                wrongArtifacts += "Empty artifact!\n";
                continue;
            }

            var museum = _repository.GetMuseums().FirstOrDefault(m => artifact.MuseumId != null && m.Id == artifact.MuseumId);


            if (museum == null)
            {
                _logger.LogWarning($"Museum not found: {artifact.MuseumId}");
                wrongArtifacts += $"Museum not found: {artifact.MuseumId} id!";
                continue;
            }

            if (!_repository.GetArtifacts().Any(a => a.Id == artifact.Id))
            {
                _logger.LogWarning($"Artifact {artifact.Id} id doesn\'t exists!");
                wrongArtifacts += $"Artifact {artifact.Id} id doesn\'t exists!\n";
                continue;
            }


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
                CoordinateX = artifact.CoordinateX,
                CoordinateY = artifact.CoordinateY
            });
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

        if (wrongArtifacts != "")
        {
            throw new Exception(wrongArtifacts);
        }

        return parseToArtifactDtoOut(artifactsToUpdate);
    }

    public async Task MoveArtifactBetweenMuseums(int artifactId, int toMuseum, BeaconDto? beacon)
    {
        var artifact = _repository.GetArtifacts().FirstOrDefault(a => a.Id == artifactId);

        if (artifact == null)
        {
            _logger.LogWarning($"Can\'t find artifact with {artifactId} id!");
            throw new ArgumentException($"Can\'t find artifact with {artifactId} id!");
        }

        var museum = _repository.GetMuseums().FirstOrDefault(m => m.Id == toMuseum);

        if (museum == null)
        {
            _logger.LogWarning($"Can\'t find museum with {toMuseum} id!");
            throw new ArgumentException($"Can\'t find museum with {toMuseum} id!");
        }

        artifact.Museum = museum;

        try
        {
            await _repository.UpdateArtifacts([artifact]);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while saving the artifacts!");
            throw new InvalidOperationException("Couldn\'t save the artifacts!");
        }
    }

    public async Task MoveArtifactInsideMuseum(int artifactId, int? toRoom, int? toFloor)
    {
        var artifact = _repository.GetArtifacts().FirstOrDefault(a => a.Id == artifactId);

        if (artifact == null)
        {
            _logger.LogWarning($"Can\'t find artifact with {artifactId} id!");
            throw new ArgumentException($"Can\'t find artifact with {artifactId} id!");
        }

        var museum = _repository.GetMuseums().FirstOrDefault(m => artifact.Museum != null && m.Id == artifact.Museum.Id);

        if (museum == null)
        {
            _logger.LogWarning($"Artifact doesn\'t belong to a museum!");
            throw new ArgumentException($"Artifact doesn\'t belong to a museum!");
        }

        if (toRoom != null)
        {
            artifact.Room = (int)toRoom;
        }

        if (toFloor != null)
        {
            artifact.Floor = (int)toFloor;
        }

        try
        {
            await _repository.UpdateArtifacts([artifact]);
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
        var wrongArtifacts = "";

        foreach (var artifactId in artifactIds)
        {
            var artifact = _repository.GetArtifacts().FirstOrDefault(a => a.Id == artifactId);

            if (artifact == null)
            {
                _logger.LogWarning($"Artifact can\'t be found: {artifactId}!");
                wrongArtifacts += $"Artifact can\'t be found: {artifactId}!\n";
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

        if (wrongArtifacts != "")
        {
            throw new Exception(wrongArtifacts);
        }
    }
}