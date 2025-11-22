using Microsoft.AspNetCore.Mvc;

namespace TAIA.Api.Controllers.InheritedControllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HealthCheckController : BaseController
    {

        public HealthCheckController()
        {
        }
        [HttpGet]
        public IActionResult Get()
        {
            LogHealty();            
            return Ok("Healthy");
        }
    }
}