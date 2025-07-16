public interface IBeaconService
{
    Task<List<BeaconDto>> GetBeacons(int? id, int? minor, int? major, string? label);

    Task AddBeacons(List<BeaconDto> beacons);

    Task UpdateBeacons(List<BeaconDto> beacons);

    Task DeleteBeacons(List<int> beaconIds);
}