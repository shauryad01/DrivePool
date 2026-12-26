using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class HelloController : ControllerBase{
    [HttpGet]
    public IActionResult test(){
        return Ok(new{message="Hello"});
    }
}