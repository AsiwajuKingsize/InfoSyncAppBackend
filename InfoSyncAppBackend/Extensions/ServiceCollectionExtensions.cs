using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Infrastructure.Services.Members;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.OpenApi.Models;

namespace InfoSyncAppBackend.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddSwaggerAPIKeyService(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "My API", Version = "v1" });

                // 🔑 Add API Key authentication to Swagger
                c.AddSecurityDefinition("ApiKey", new OpenApiSecurityScheme
                {
                    Description = "API Key needed to access the endpoints. X-API-KEY: {key}",
                    In = ParameterLocation.Header,
                    Name = "X-API-KEY",
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "ApiKeyScheme"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "ApiKey"
                            },
                            Scheme = "ApiKeyScheme",
                            Name = "X-API-KEY",
                            In = ParameterLocation.Header
                        },
                        new List<string>()
                    }
                });
                        });

        }
       
    }
}
