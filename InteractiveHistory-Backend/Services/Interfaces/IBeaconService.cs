public interface IBeaconService
{
    Task<List<BeaconDto>> GetBeacons(string? id, int? minor, int? major, string? label, int? txPower, int? powerFromOneMeter);

    Task AddBeacons(List<BeaconDto> beacons);

    Task UpdateBeacons(List<BeaconDto> beacons);

    Task DeleteBeacons(List<BeaconDto> beacons);
}