public interface IBeaconRepository
{
    IQueryable<Beacons> GetBeacons();
    Task AddBeacons(List<Beacons> beacons);
    Task UpdateBeacons(List<Beacons> beacons);
    Task DeleteBeacons(List<Beacons> beacons);
}