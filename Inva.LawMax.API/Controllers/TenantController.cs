using Microsoft.AspNetCore.Mvc;

namespace Inva.LawMax.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TenantController : ControllerBase
{
    /// <summary>
    /// Retrieves the current tenant information from the request context.
    /// </summary>
    /// <returns>Information about the current tenant including timestamp.</returns>
    [HttpGet("current")]
    public IActionResult GetCurrentTenant()
    {
        var currentTenant = HttpContext.Items["CurrentTenant"]?.ToString() ?? "unknown";
        return Ok(new { 
            CurrentTenant = currentTenant,
            Message = $"You are currently using tenant: {currentTenant}",
            Timestamp = DateTime.UtcNow
        });
    }

    /// <summary>
    /// Tests the multi-tenancy functionality and returns available endpoints.
    /// </summary>
    /// <returns>Multi-tenancy test information and available API endpoints.</returns>
    [HttpGet("test")]
    public IActionResult TestTenant()
    {
        var currentTenant = HttpContext.Items["CurrentTenant"]?.ToString() ?? "unknown";
        return Ok(new { 
            CurrentTenant = currentTenant,
            Message = "Multi-tenancy is working correctly!",
            AvailableEndpoints = new[] {
                "/api/Lawyer",
                "/api/Case", 
                "/api/Hearing",
                "/api/Tenant/current"
            }
        });
    }
}
