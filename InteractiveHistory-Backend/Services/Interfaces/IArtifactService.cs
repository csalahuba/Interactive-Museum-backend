public interface IArtifactService
{
    Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels, int? beaconId);
    Task AddArtifact(List<ArtifactsDtoIn> artifacts);
    Task UpdateArtifact(List<ArtifactsDtoIn> artifacts);
    Task MoveArtifactBetweenMuseums(int artifactId, int toMuseum, int? beaconId);
    Task MoveArtifactInsideMuseum(int artifactId, int? toRoom, int? toFloor, int? beaconId);
    Task DeleteArtifact(List<int> artifactIds);
}