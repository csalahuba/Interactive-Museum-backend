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
            throw new KeyNotFoundException("Can\'t find any artifact");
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
            throw new KeyNotFoundException("Can\'t find any artifact");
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
                Longitude = a.Museum.Longitude
            },
            Beacon = new BeaconsDtoOut
            {
                Id = a.Beacon != null ? a.Beacon.Id : null,
                Minor = a.Beacon != null ? a.Beacon.Minor : null,
                Major = a.Beacon != null ? a.Beacon.Major : null,
                Label = a.Beacon != null ? a.Beacon.Label : null
            }
            
        }).ToListAsync();
    }

    public async Task AddArtifact(List<ArtifactsDtoIn> artifacts)
    {
        foreach (var artifact in artifacts)
        {
            var museum = _repository.GetMuseums().FirstOrDefault(m => m.Id == artifact.MuseumId);
            var beacons = _repository.GetBeacons().FirstOrDefault(b => b.Id == artifact.BeaconId);

            if (museum != null)
            {
                var artifactToAdd = new Artifacts
                {
                    Id = artifact.Id,
                    Floor = artifact.Floor,
                    Room = artifact.Room,
                    ArtifactName = artifact.ArtifactName,
                    ArtifactDescription = artifact.ArtifactDescription,
                    ArtifactImages = artifact.ArtifactImages,
                    Labels = artifact.Labels,
                    Museum = new Museums
                    {
                        Id = museum.Id,
                        MuseumName = museum.MuseumName,
                        MuseumDescription = museum.MuseumDescription,
                        MuseumImages = museum.MuseumImages,
                        Latitude = museum.Latitude,
                        Longitude = museum.Longitude,
                        Artifacts = museum.Artifacts,
                        Beacons = museum.Beacons
                    },
                    Beacon = beacons != null ? new Beacons
                    {
                        Id = beacons.Id,
                        Minor = beacons.Minor,
                        Major = beacons.Major,
                        Label = beacons.Label
                    } : null
                };

                if (artifactToAdd == null)
                {
                    throw new ArgumentException($"Can\'t add artifact with {artifact.Id} id");
                }

                await _repository.AddArtifact(artifactToAdd);
            }
            else
            {
                _logger.LogWarning($"Can\'t add artifact, museum with {artifact.MuseumId} id doesn\'t exists");
            }
        }
    }

    public async Task UpdateArtifact(List<ArtifactsDtoIn> artifacts)
    {
        foreach (var artifact in artifacts)
        {
            if (artifact != null)
            {
                var museum = _repository.GetMuseums().FirstOrDefault(m => m.Id == artifact.MuseumId);
                var beacons = _repository.GetBeacons().FirstOrDefault(b => b.Id == artifact.BeaconId);

                if (museum != null)
                {
                    var artifactToUpdate = new Artifacts
                    {
                        Id = artifact.Id,
                        Floor = artifact.Floor,
                        Room = artifact.Room,
                        ArtifactName = artifact.ArtifactName,
                        ArtifactDescription = artifact.ArtifactDescription,
                        ArtifactImages = artifact.ArtifactImages,
                        Labels = artifact.Labels,
                        Museum = new Museums
                        {
                            Id = museum.Id,
                            MuseumName = museum.MuseumName,
                            MuseumDescription = museum.MuseumDescription,
                            MuseumImages = museum.MuseumImages,
                            Latitude = museum.Latitude,
                            Longitude = museum.Longitude,
                            Artifacts = museum.Artifacts,
                            Beacons = museum.Beacons
                        },
                        Beacon = beacons != null ? new Beacons
                        {
                            Id = beacons.Id,
                            Minor = beacons.Minor,
                            Major = beacons.Major,
                            Label = beacons.Label
                        } : null
                    };

                    if (artifactToUpdate == null)
                    {
                        throw new ArgumentException($"Can\'t update artifact with {artifact.Id} id");
                    }

                    await _repository.UpdateArtifact(artifactToUpdate);
                }
                else
                {
                    _logger.LogWarning($"Can\'t update artifact, museum with {artifact.MuseumId} id doesn\'t exists");
                }
            }
        }
    }

    public async Task DeleteArtifact(List<int> artifactIds)
    {
        foreach (var artifactId in artifactIds)
        {
            var artifactToDelete = _repository.GetArtifacts().First(a => a.Id == artifactId);

            if (artifactToDelete == null)
            {
                throw new ArgumentException($"Can\'t delete artifact with {artifactId} id");
            }

            await _repository.DeleteArtifact(artifactToDelete);
        }
    }
}