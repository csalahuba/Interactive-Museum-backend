public interface IMuseumService
{
    Task<List<MuseumsDtoOut>> GetMuseums(int? id, string? museumName, int? Latitude, int? longitude, int? artifactId, string? artifactName);
    Task AddMuseums(List<MuseumsDtoIn> museums);
    Task UpdateMuseums(List<MuseumsDtoIn> museums);
    Task DeleteMuseums(List<int> museumIds);
}