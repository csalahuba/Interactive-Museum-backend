public interface IMuseumRepository
{
    IQueryable<Museums> GetMuseums();
    IQueryable<Beacons> GetBeacons();
    IQueryable<Artifacts> GetArtifacts();
    Task AddMuseums(List<Museums> museums);
    Task UpdateMuseums(List<Museums> museums);
    Task DeleteMuseums(List<Museums> museums, List<Beacons> beacons);
}