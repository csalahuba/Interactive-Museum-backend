public interface IBeaconRepository
{
    IQueryable<Beacons> GetBeacons();
    IQueryable<Artifacts> GetArtifacts();
    IQueryable<Museums> GetMuseums();
    Task AddBeacons(List<Beacons> beacons);
    Task UpdateBeacons(List<Beacons> beacons);
    Task DeleteBeacons(List<Beacons> beacons);
}