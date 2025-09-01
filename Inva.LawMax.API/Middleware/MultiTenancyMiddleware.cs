using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Primitives;
using Microsoft.Extensions.Configuration;

namespace Inva.LawMax.API.Middleware;

public class MultiTenancyMiddleware
{
    private readonly RequestDelegate _next;
    private readonly IConfiguration _configuration;

    public MultiTenancyMiddleware(RequestDelegate next, IConfiguration configuration)
    {
        _next = next;
        _configuration = configuration;
    }

    /// <summary>
    /// Processes the HTTP request and resolves the tenant from headers or query parameters.
    /// </summary>
    /// <param name="context">The HTTP context for the request.</param>
    /// <returns>A task that represents the asynchronous operation.</returns>
    public async Task InvokeAsync(HttpContext context)
    {
        var tenant = context.Request.Headers["X-Tenant"].FirstOrDefault() 
                    ?? context.Request.Query["tenant"].FirstOrDefault();

        if (string.IsNullOrEmpty(tenant))
        {
            tenant = _configuration["MultiTenancy:DefaultTenant"] ?? "default";
        }

        if (!IsValidTenant(tenant))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync($"Invalid tenant: {tenant}");
            return;
        }

        context.Items["CurrentTenant"] = tenant;

        await _next(context);
    }

    /// <summary>
    /// Validates whether the provided tenant identifier is valid.
    /// </summary>
    /// <param name="tenant">The tenant identifier to validate.</param>
    /// <returns>True if the tenant is valid; otherwise, false.</returns>
    private bool IsValidTenant(string tenant)
    {
        if (string.IsNullOrWhiteSpace(tenant))
            return false;

        var invalidChars = new[] { '/', '\\', ':', '*', '?', '"', '<', '>', '|', ' ' };
        if (invalidChars.Any(c => tenant.Contains(c)))
            return false;

        var useStrictValidation = _configuration.GetValue<bool>("MultiTenancy:UseStrictValidation", false);
        
        if (useStrictValidation)
        {
            var allowedTenants = _configuration.GetSection("MultiTenancy:AllowedTenants").Get<string[]>();
            if (allowedTenants != null && allowedTenants.Length > 0)
            {
                return allowedTenants.Contains(tenant);
            }
        }

        return true;
    }
}

public static class MultiTenancyMiddlewareExtensions
{
    /// <summary>
    /// Adds multi-tenancy middleware to the application pipeline.
    /// </summary>
    /// <param name="builder">The application builder.</param>
    /// <returns>The application builder for chaining.</returns>
    public static IApplicationBuilder UseMultiTenancy(this IApplicationBuilder builder)
    {
        return builder.UseMiddleware<MultiTenancyMiddleware>();
    }
}
