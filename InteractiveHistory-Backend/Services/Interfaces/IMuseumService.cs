public interface IMuseumService
{
    Task<List<MuseumsDtoOut>> GetMuseums(int? id, string? museumName, int? Latitude, int? longitude, int? artifactId, string? artifactName);
    Task<List<MuseumsDtoOut>> AddMuseums(List<MuseumsDtoIn> museums);
    Task<List<MuseumsDtoOut>> UpdateMuseums(List<MuseumsDtoIn> museums);
    Task DeleteMuseums(List<int> museumIds);
}