using Microsoft.AspNetCore.Mvc;

namespace Inva.LawMax.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PerformanceController : ControllerBase
{
    private readonly ILogger<PerformanceController> _logger;

    public PerformanceController(ILogger<PerformanceController> logger)
    {
        _logger = logger;
    }

    /// <summary>
    /// Tests a fast endpoint that responds immediately.
    /// </summary>
    /// <returns>Fast response information with current tenant.</returns>
    [HttpGet("test-fast")]
    public IActionResult TestFast()
    {
        _logger.LogInformation("Fast endpoint called");
        return Ok(new { 
            Message = "Fast response",
            Timestamp = DateTime.UtcNow,
            Tenant = HttpContext.Items["CurrentTenant"]?.ToString()
        });
    }

    /// <summary>
    /// Tests a medium-speed endpoint with a 300ms delay.
    /// </summary>
    /// <returns>Medium response information with current tenant.</returns>
    [HttpGet("test-medium")]
    public async Task<IActionResult> TestMedium()
    {
        _logger.LogInformation("Medium endpoint called");
        await Task.Delay(300);
        return Ok(new { 
            Message = "Medium response",
            Timestamp = DateTime.UtcNow,
            Tenant = HttpContext.Items["CurrentTenant"]?.ToString()
        });
    }

    /// <summary>
    /// Tests a slow endpoint with a 1.5 second delay.
    /// </summary>
    /// <returns>Slow response information with current tenant.</returns>
    [HttpGet("test-slow")]
    public async Task<IActionResult> TestSlow()
    {
        _logger.LogWarning("Slow endpoint called");
        await Task.Delay(1500);
        return Ok(new { 
            Message = "Slow response",
            Timestamp = DateTime.UtcNow,
            Tenant = HttpContext.Items["CurrentTenant"]?.ToString()
        });
    }

    /// <summary>
    /// Retrieves information about the logging configuration.
    /// </summary>
    /// <returns>Logging configuration details and current tenant.</returns>
    [HttpGet("logs-info")]
    public IActionResult GetLogsInfo()
    {
        return Ok(new { 
            LogFilesLocation = "logs/",
            LogFileName = "lawmax-{Date}.log",
            MaxFileSize = "10MB",
            RetentionDays = 31,
            CurrentTenant = HttpContext.Items["CurrentTenant"]?.ToString()
        });
    }
}
