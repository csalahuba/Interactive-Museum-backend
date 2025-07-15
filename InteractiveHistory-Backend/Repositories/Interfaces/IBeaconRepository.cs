public interface IBeaconRepository
{
    IQueryable<Beacons> GetBeacons();
    Task AddBeacon(Beacons beacon);
    Task UpdateBeacon(Beacons beacon);
    Task DeleteBeacon(Beacons beacon);
}