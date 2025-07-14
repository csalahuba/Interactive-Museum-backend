using Microsoft.EntityFrameworkCore;

public class BeaconService : IBeaconService
{
    public readonly IBeaconRepository _repository;

    public BeaconService(IBeaconRepository beaconRepository)
    {
        _repository = beaconRepository;
    }
}