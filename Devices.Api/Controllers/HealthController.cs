using Microsoft.AspNetCore.Mvc;
using Devices.Api.Contracts.Responses;

namespace Devices.Api.Controllers
{
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        [HttpGet]
        public IActionResult Get()
        {
            return Ok(new HealthResponse
            {
                Status = "Healthy",
                Message = "API is running"
            });
        }
    }
}
