using Microsoft.Extensions.DependencyInjection;
using Inva.LawMax.Application.Interfaces;
using Inva.LawMax.Application.Services;

namespace Inva.LawMax.Application;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Register Application Services
        services.AddScoped<ILawyerService, LawyerService>();
        services.AddScoped<ICaseService, CaseService>();
        services.AddScoped<IHearingService, HearingService>();

        return services;
    }
}
