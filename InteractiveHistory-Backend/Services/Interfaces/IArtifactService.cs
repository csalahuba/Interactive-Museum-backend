public interface IArtifactService
{
    Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels, int? beacon);
    Task<List<ArtifactProjectionDtoOut>> GetEvaluatedArtifacts(ArtifactProjectionDtoIn questionaireWeights);
    Task<List<ArtifactsDtoOut>> AddArtifact(List<ArtifactsDtoIn> artifacts);
    Task<List<ArtifactsDtoOut>> UpdateArtifact(List<ArtifactsDtoIn> artifacts);
    Task MoveArtifactBetweenMuseums(int artifactId, int toMuseum, BeaconDto? beacon);
    Task MoveArtifactInsideMuseum(int artifactId, int? toRoom, int? toFloor, BeaconDto? beacon);
    Task DeleteArtifact(List<int> artifactIds);
}