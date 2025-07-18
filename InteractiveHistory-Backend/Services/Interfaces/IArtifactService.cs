public interface IArtifactService
{
    Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels, BeaconDto? beacon);
    Task AddArtifact(List<ArtifactsDtoIn> artifacts);
    Task UpdateArtifact(List<ArtifactsDtoIn> artifacts);
    Task MoveArtifactBetweenMuseums(int artifactId, int toMuseum, BeaconDto? beacon);
    Task MoveArtifactInsideMuseum(int artifactId, int? toRoom, int? toFloor, BeaconDto? beacon);
    Task DeleteArtifact(List<int> artifactIds);
}