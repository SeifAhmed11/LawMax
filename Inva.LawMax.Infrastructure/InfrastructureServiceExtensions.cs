using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Inva.LawMax.Domain.Entities;
using Inva.LawMax.Domain.Interfaces;
using Inva.LawMax.Infrastructure.Data;
using Inva.LawMax.Infrastructure.Repositories;

namespace Inva.LawMax.Infrastructure;

public static class InfrastructureServiceExtensions
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
    {
        // Add DbContext
        services.AddDbContext<LawMaxDbContext>(options =>
            options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

        // Register Repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IGenericRepository<Lawyer>, LawyerRepository>();
        services.AddScoped<IGenericRepository<Case>, CaseRepository>();
        services.AddScoped<IGenericRepository<Hearing>, HearingRepository>();

        return services;
    }
}
