using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Inva.LawMax.API.Middleware;

public class PerformanceMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceMiddleware> _logger;

    public PerformanceMiddleware(RequestDelegate next, ILogger<PerformanceMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    /// <summary>
    /// Processes the HTTP request and measures its execution time.
    /// </summary>
    /// <param name="context">The HTTP context for the request.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        var startTime = DateTime.UtcNow;
        var stopwatch = System.Diagnostics.Stopwatch.StartNew();

        try
        {
            await _next(context);
        }
        finally
        {
            stopwatch.Stop();
            var elapsed = stopwatch.ElapsedMilliseconds;
            var endTime = DateTime.UtcNow;

            var logMessage = new
            {
                Timestamp = endTime,
                Method = context.Request.Method,
                Path = context.Request.Path,
                StatusCode = context.Response.StatusCode,
                ElapsedMs = elapsed,
                Tenant = context.Items["CurrentTenant"]?.ToString() ?? "unknown",
                UserAgent = context.Request.Headers["User-Agent"].FirstOrDefault(),
                IPAddress = context.Connection.RemoteIpAddress?.ToString()
            };

            if (elapsed > 1000)
            {
                _logger.LogWarning("Slow request detected: {LogMessage}", logMessage);
            }
            else if (elapsed > 500)
            {
                _logger.LogInformation("Medium performance request: {LogMessage}", logMessage);
            }
            else
            {
                _logger.LogDebug("Fast request: {LogMessage}", logMessage);
            }
        }
    }
}

public static class PerformanceMiddlewareExtensions
{
    /// <summary>
    /// Adds performance logging middleware to the application pipeline.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The application builder for chaining.</returns>
    public static IApplicationBuilder UsePerformanceLogging(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<PerformanceMiddleware>();
    }
}
