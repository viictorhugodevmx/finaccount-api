using FinAccountApi.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace FinAccountApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    [HttpGet]
    public IActionResult GetHealth()
    {
        var health = new
        {
            status = "Healthy",
            service = "finaccount-api",
            checkedAtUtc = DateTime.UtcNow
        };

        return Ok(ApiResponse<object>.Ok(
            health,
            "API is healthy."
        ));
    }
}
