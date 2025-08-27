using InfoSyncAppBackend.Application.Interfaces.Members;
using InfoSyncAppBackend.Infrastructure.Services.Members;
using Microsoft.AspNetCore.Authentication.JwtBearer;

namespace InfoSyncAppBackend.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static void AddJwtBearerService(this IServiceCollection services)
        {

            services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(jwtOptions =>
            {
                jwtOptions.Authority = "https://your-identity-server.com"; // Replace with your identity server URL
                jwtOptions.Audience = "your-api-audience"; // Replace with your API's audience
                // Add token validation parameters as needed
            });

        }
    }
}
