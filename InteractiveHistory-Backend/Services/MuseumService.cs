using Microsoft.EntityFrameworkCore;

public class MuseumService : IMuseumService
{
    public readonly IMuseumRepository _repository;

    public MuseumService(IMuseumRepository museumRepository)
    {
        _repository = museumRepository;
    }
}