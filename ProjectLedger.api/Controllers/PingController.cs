using Microsoft.AspNetCore.Mvc;

namespace ProjectLedger.api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PingController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok(new {message = "pong"});
    }

    [HttpGet("{name}")]
    public IActionResult Greet(string name)
    {
        return Ok(new { message = $"Hello {name}"});
    }

    [HttpGet("echo")]
    public IActionResult Echo(string text, int count = 1)
    {
        return Ok(new {text, count});
    }
    
    [HttpPost("echo")]
    public ActionResult<EchoResponse> EchoPost(EchoRequest request)
    {
        if (request.Count < 1)
        {
            return BadRequest();
        }

        return new EchoResponse()
        {
            Received = request.Text,
            Count = request.Count
        };
    }

}
public class EchoRequest
{
    public required string Text { get; set; }
    public int Count { get; set; } = 1;
}

public class EchoResponse
{
    public required string Received { get; set; }
    public int Count { get; set; }
}