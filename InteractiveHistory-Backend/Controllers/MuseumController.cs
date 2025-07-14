using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class MuseumController : Controller
{
    private readonly IMuseumService _service;

    public MuseumController(IMuseumService museumService)
    {
        _service = museumService;
    }
}