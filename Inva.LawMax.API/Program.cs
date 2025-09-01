using Microsoft.EntityFrameworkCore;
using Inva.LawMax.Application;
using Inva.LawMax.Infrastructure;
using Inva.LawMax.API.Middleware;
using Inva.LawMax.Domain.Entities;
using Serilog;

namespace Inva.LawMax.API;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        Log.Logger = new LoggerConfiguration()
            .ReadFrom.Configuration(builder.Configuration)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File("logs/lawmax-.log", rollingInterval: RollingInterval.Day)
            .CreateLogger();

        builder.Host.UseSerilog();

        builder.Services.AddControllers();

        builder.Services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", policy =>
            {
                policy.AllowAnyOrigin()
                      .AllowAnyMethod()
                      .AllowAnyHeader();
            });
        });

        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen();

        builder.Services.AddAutoMapper(typeof(Program).Assembly, typeof(Inva.LawMax.Application.Mappings.MappingProfile).Assembly);

        builder.Services.AddInfrastructureServices(builder.Configuration);

        builder.Services.AddApplicationServices();

        var app = builder.Build();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        app.UseHttpsRedirection();

        app.UseCors("AllowAll");

        app.UsePerformanceLogging();

        app.UseMultiTenancy();

        app.UseAuthorization();

        app.MapControllers();

        using (var scope = app.Services.CreateScope())
        {
            var context = scope.ServiceProvider.GetRequiredService<Inva.LawMax.Infrastructure.Data.LawMaxDbContext>();
            context.Database.EnsureCreated();
            
            if (!context.Lawyers.Any())
            {
                SeedData(context);
            }
        }

        app.Run();
    }

    private static void SeedData(Inva.LawMax.Infrastructure.Data.LawMaxDbContext context)
    {
        var lawyers = new[]
        {
            new Inva.LawMax.Domain.Entities.Lawyer
            {
                Name = "أحمد محمد",
                Position = "محامي استئناف",
                Mobile = "0123456789",
                Address = "شارع النيل، القاهرة"
            },
            new Inva.LawMax.Domain.Entities.Lawyer
            {
                Name = "فاطمة علي",
                Position = "محامي مدني",
                Mobile = "0987654321",
                Address = "شارع التحرير، الإسكندرية"
            }
        };

        context.Lawyers.AddRange(lawyers);
        context.SaveChanges();

        var cases = new[]
        {
            new Inva.LawMax.Domain.Entities.Case
            {
                Number = "قضية رقم 123/2024",
                Year = 2024,
                LitigationDegree = "استئناف",
                FinalVerdict = "قبول الاستئناف",
                LawyerId = lawyers[0].Id
            },
            new Inva.LawMax.Domain.Entities.Case
            {
                Number = "قضية رقم 456/2024",
                Year = 2024,
                LitigationDegree = "أول درجة",
                FinalVerdict = "قبول الدعوى",
                LawyerId = lawyers[1].Id
            }
        };

        context.Cases.AddRange(cases);
        context.SaveChanges();

        var hearings = new[]
        {
            new Inva.LawMax.Domain.Entities.Hearing
            {
                Date = DateTime.Now.AddDays(-30),
                Decision = "تأجيل الجلسة",
                CaseId = cases[0].Id
            },
            new Inva.LawMax.Domain.Entities.Hearing
            {
                Date = DateTime.Now.AddDays(-15),
                Decision = "إصدار الحكم",
                CaseId = cases[1].Id
            }
        };

        context.Hearings.AddRange(hearings);
        context.SaveChanges();
    }
}
