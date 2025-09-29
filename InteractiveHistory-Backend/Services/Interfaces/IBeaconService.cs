public interface IBeaconService
{
    Task<List<BeaconDto>> GetBeacons(string? id, int? museumId, int? minor, int? major, string? label, int? txPower, int? powerFromOneMeter, double? coordinateX, double? coordinateY);

    Task<List<BeaconDto>> AddBeacons(List<BeaconDto> beacons);

    Task<List<BeaconDto>> UpdateBeacons(List<BeaconDto> beacons);

    Task DeleteBeacons(List<BeaconDto> beacons);
}