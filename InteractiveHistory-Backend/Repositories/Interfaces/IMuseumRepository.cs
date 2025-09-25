public interface IMuseumRepository
{
    IQueryable<Museums> GetMuseums();
    IQueryable<Beacons> GetBeacons();
    IQueryable<Artifacts> GetArtifacts();
    IQueryable<Questions> GetQuestions();
    Task AddMuseums(List<Museums> museums);
    Task UpdateMuseums(List<Museums> museums);
    Task DeleteMuseums(List<Museums> museums, List<Beacons> beacons, List<Questions> questions);
}