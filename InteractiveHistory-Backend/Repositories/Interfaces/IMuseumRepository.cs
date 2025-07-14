public interface IMuseumRepository
{
    IQueryable<Museums> GetMuseums();
    Task AddMuseums(List<Museums> museums);
    Task UpdateMuseums(List<Museums> museums);
    Task DeleteMuseums(List<Museums> museums);
}