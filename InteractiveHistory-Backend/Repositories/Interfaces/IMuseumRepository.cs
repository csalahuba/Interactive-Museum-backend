public interface IMuseumRepository
{
    IQueryable<Museums> GetMuseums();
    Task AddMuseum(Museums museum);
    Task UpdateMuseum(Museums museum);
    Task DeleteMuseum(Museums museum);
}