//using AutoMapper;
using FluentValidation;
using InfoSyncAppBackend.Application.DTOs;
using InfoSyncAppBackend.Application.Interfaces.Common;
using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Application.Interfaces.Persistence;
//using InfoSyncAppBackend.Application.Mappings;
using InfoSyncAppBackend.Application.Validation;
using InfoSyncAppBackend.Infrastructure.Data;
using InfoSyncAppBackend.Infrastructure.Repositories;
using InfoSyncAppBackend.Infrastructure.Services.Common;
using InfoSyncAppBackend.Infrastructure.Services.Members;
using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace InfoSyncAppBackend.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        // Application-layer services
        services.AddScoped<IMemberSubmissionService, MemberSubmissionService>();

        return services;
    }

    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Cross-cutting infrastructure
        services.AddSingleton<ILoggerManager, LoggerManager>();
        services.AddScoped<IPaginationService, PaginationService>();

        // Add repositories
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
        services.AddScoped<IMemberContactUpdateRepository, MemberContactUpdateRepository>();
        services.AddScoped<IMemberContactAnalyticsRepository, MemberContactAnalyticsRepository>();

        return services;
    }

    public static IServiceCollection AddProjectServices(this IServiceCollection services)
    {
        services.AddScoped<IValidator<MemberSubmissionDto>, MemberSubmissionValidator>();

        return services;
    }
    
    //public static IServiceCollection AddAutoMapperProfiles(this IServiceCollection services)
    //{
    //    services.AddSingleton<IMapper>(provider =>
    //    {
    //        var loggerFactory = provider.GetRequiredService<ILoggerFactory>();

    //        var config = new MapperConfiguration(cfg =>
    //        {
    //            cfg.AddProfile<AutoMapperProfile>();
    //        }, loggerFactory);

    //        return config.CreateMapper();
    //    });

    //    return services;
    //}
    
    public static IServiceCollection AddDatabase(this IServiceCollection services, IConfiguration config)
    {
        services.AddDbContext<AppDbContext>(options =>
        {
            options.UseNpgsql(
                config.GetConnectionString("DefaultConnection"),
                npgsqlOptions =>
                {
                    npgsqlOptions.EnableRetryOnFailure();
                    npgsqlOptions.MigrationsHistoryTable("__EFMigrationsHistory", "public");
                });
        });

        return services;
    }

    public static void ApplyMigrations(this IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        dbContext.Database.Migrate();
    }
}