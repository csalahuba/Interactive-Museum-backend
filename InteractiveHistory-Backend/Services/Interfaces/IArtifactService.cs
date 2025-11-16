public interface IArtifactService
{
    Task<List<ArtifactsDto>> GetArtifacts(int? museumId, int? artifactId, string? museumName, string? artifactName, int? floor, int? room, List<string>? labels);
    Task<List<ArtifactValuationDtoOut>> GetEvaluatedArtifacts(ArtifactValuationDtoIn questionaireWeights);
    Task<List<ArtifactsDto>> AddArtifact(List<ArtifactsDto> artifacts);
    Task<List<ArtifactsDto>> UpdateArtifact(List<ArtifactsDto> artifacts);
    Task DeleteArtifact(List<int> artifactIds);
}