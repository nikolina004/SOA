using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace soa1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SampleController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new { message = "Hello from SOA!" });
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            return Ok(new { id, name = "Sample" });
        }
    }
}
