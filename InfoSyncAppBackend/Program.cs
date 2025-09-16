using InfoSyncAppBackend.API.Extensions;
using InfoSyncAppBackend.API.Middleware;
using InfoSyncAppBackend.Extensions;
using Mapster;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.OpenApi.Models;
using Serilog;
using System.Reflection;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services
    .AddApplicationServices()
    .AddInfrastructureServices()
    .AddDatabase(builder.Configuration)
    .AddProjectServices();
TypeAdapterConfig.GlobalSettings.Scan(Assembly.GetExecutingAssembly());
builder.Services.AddLogging();
builder.Services.AddHttpContextAccessor();

//Add support to logging with SERILOG
builder.Host.UseSerilog((context, configuration) =>
    configuration.ReadFrom.Configuration(context.Configuration));

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    options.AddFixedWindowLimiter("fixed", opt =>
    {
        opt.PermitLimit = builder.Configuration.GetValue<int>("RateLimitConfig:RequestLimit");
        opt.Window = TimeSpan.FromSeconds(builder.Configuration.GetValue<int>("RateLimitConfig:TimeSpan"));
        //opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
        //opt.QueueLimit = builder.Configuration.GetValue<int>("RateLimitConfig:QueueLimit");
    });
});
builder.Services.AddSwaggerAPIKeyService();
var app = builder.Build();

// Run migrations automatically
app.ApplyMigrations();
app.UseSerilogRequestLogging();
app.UseMiddleware<ExceptionMiddleware>();
app.UseHttpsRedirection();
app.UseCors();
app.UseRateLimiter();
app.UseMiddleware<ApiKeyMiddleware>();
app.UseAuthorization();
app.MapControllers();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();   
}

app.UseHttpsRedirection();

app.Run();