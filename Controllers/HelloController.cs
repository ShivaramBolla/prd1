using Microsoft.AspNetCore.Mvc;

namespace SampleProject.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloController : ControllerBase
    {
        [HttpGet]
        public string Get() => "Hello from API!";
    }
}
