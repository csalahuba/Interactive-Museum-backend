public interface IBeaconService
{
    Task<List<BeaconDto>> GetBeacons(string? id, int? minor, int? major, string? label);

    Task AddBeacons(List<BeaconDto> beacons);

    Task UpdateBeacons(List<BeaconDto> beacons);

    Task DeleteBeacons(List<string> beaconIds);
}