public interface IArtifactRepository
{
    IQueryable<Artifacts> GetArtifacts();
    IQueryable<Museums> GetMuseums();
    IQueryable<Beacons> GetBeacons();
    Task AddArtifact(Artifacts artifact);
    Task UpdateArtifact(Artifacts artifact);
    Task DeleteArtifact(Artifacts artifact);
}