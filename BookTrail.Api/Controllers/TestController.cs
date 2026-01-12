using Microsoft.AspNetCore.Mvc;

namespace BookTrail.Api.Controllers;

[ApiController]
[Route("api/test")]
public class TestController : ControllerBase
{
    [HttpGet]
    public string Ping() => "pong";
}
