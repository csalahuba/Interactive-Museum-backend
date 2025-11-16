public interface IMuseumService
{
    Task<List<MuseumsDto>> GetMuseums(int? id);
    Task<List<MuseumProjectionDto>> GetMuseumProjections(int? id, string? museumName, double? latitudeMin, double? longitudeMin, double? latitudeMax, double? longitudeMax);
    Task<List<MuseumsDto>> AddMuseums(List<MuseumsDto> museums);
    Task<List<MuseumsDto>> UpdateMuseums(List<MuseumsDto> museums);
    Task DeleteMuseums(List<int> museumIds);
}