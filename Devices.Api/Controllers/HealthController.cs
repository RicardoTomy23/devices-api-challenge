using Microsoft.AspNetCore.Mvc;
using Devices.Api.Contracts.Responses;

namespace Devices.Api.Controllers
{
    // Marks this as an API controller and sets the base route to "health"
    [ApiController]
    [Route("health")]
    public class HealthController : ControllerBase
    {
        // Simple GET endpoint for liveness checks
        [HttpGet]
        public IActionResult Get()
        {
            // Returns 200 OK with a standard health response
            return Ok(new HealthResponse
            {
                Status = "Healthy",       // Quick status indicator
                Message = "API is running" // Human-readable message
            });
        }
    }
}