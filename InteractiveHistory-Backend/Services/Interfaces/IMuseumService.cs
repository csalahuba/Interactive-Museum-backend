public interface IMuseumService
{
    Task<List<MuseumsDtoOut>> GetMuseums(int? id);
    Task<List<MuseumProjectionDto>> GetMuseumProjections(int? id, string? museumName, double? latitudeMin, double? longitudeMin, double? latitudeMax, double? longitudeMax);
    Task<List<MuseumsDtoIn>> AddMuseums(List<MuseumsDtoIn> museums);
    Task<List<MuseumsDtoIn>> UpdateMuseums(List<MuseumsDtoIn> museums);
    Task DeleteMuseums(List<int> museumIds);
}