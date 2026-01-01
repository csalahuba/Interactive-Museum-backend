public interface IArtifactService
{
    Task<List<ArtifactsDtoOut>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels);
    Task<List<ArtifactProjectionDtoOut>> GetEvaluatedArtifacts(ArtifactProjectionDtoIn questionaireWeights);
    Task<List<ArtifactsDtoOut>> AddArtifact(List<ArtifactsDtoIn> artifacts);
    Task<List<ArtifactsDtoOut>> UpdateArtifact(List<ArtifactsDtoIn> artifacts);
    Task DeleteArtifact(List<int> artifactIds);
}