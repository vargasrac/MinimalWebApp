using Microsoft.AspNetCore.Mvc;

namespace MinimalWebApp.Controllers
{
    [ApiController]
    [Route("version")]
    public class VersionController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new
            {
                Version = "1.0.2"
            });
        }
    }
}
