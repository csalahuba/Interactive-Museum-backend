public interface IArtifactRepository
{
    IQueryable<Artifacts> GetArtifacts();
    Task AddArtifacts(List<Artifacts> artifacts);
    Task UpdateArtifacts(List<Artifacts> artifacts);
    Task DeleteArtifacts(List<Artifacts> artifacts);
}