using Microsoft.AspNetCore.Mvc;

namespace ChatTgSosat.Controllers;

[Route("api/[controller]")]
[ApiController]
public class GetRandomValueController :ControllerBase
{
    private Random _random;
    public GetRandomValueController()
    {
        _random = new Random();
    }
    
    [HttpGet]
    public IActionResult GetRandomValue()
    {
        return Ok(_random.Next(1, 100));
    }
}