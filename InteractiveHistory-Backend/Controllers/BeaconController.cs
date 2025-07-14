using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class BeaconController : Controller
{
    private readonly IBeaconService _service;

    public BeaconController(IBeaconService beaconService)
    {
        _service = beaconService;
    }
}