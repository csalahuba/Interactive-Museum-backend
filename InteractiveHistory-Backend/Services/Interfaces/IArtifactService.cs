public interface IArtifactService
{
    Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels, string? beaconId);
    Task AddArtifact(List<ArtifactsDtoIn> artifacts);
    Task UpdateArtifact(List<ArtifactsDtoIn> artifacts);
    Task MoveArtifactBetweenMuseums(int artifactId, int toMuseum, string? beaconId);
    Task MoveArtifactInsideMuseum(int artifactId, int? toRoom, int? toFloor, string? beaconId);
    Task DeleteArtifact(List<int> artifactIds);
}