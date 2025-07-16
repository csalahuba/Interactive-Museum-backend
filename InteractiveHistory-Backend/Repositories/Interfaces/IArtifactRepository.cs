public interface IArtifactRepository
{
    IQueryable<Artifacts> GetArtifacts();
    IQueryable<Museums> GetMuseums();
    IQueryable<Beacons> GetBeacons();
    Task AddArtifacts(List<Artifacts> artifacts);
    Task UpdateArtifacts(List<Artifacts> artifacts);
    Task DeleteArtifacts(List<Artifacts> artifacts);
}