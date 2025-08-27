using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Net;

namespace InfoSyncAppBackend.API.Middleware;

public class ExceptionMiddleware
{
    private readonly ILogger<ExceptionMiddleware> _logger;
    private readonly RequestDelegate _next;

    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception");

            var problemDetails = new ProblemDetails
            {
                Type = "/errors/UnknownError", // Custom error type
                Title = "An unexpected error occurred.",
                Status = (int)HttpStatusCode.InternalServerError,
                Detail = ex.Message,
                Instance = context.Request.Path // Identifies where the error occurred
            };

            // Add custom fields dynamically
            problemDetails.Extensions["errorCode"] = "ERR-500";
            problemDetails.Extensions["timestamp"] = DateTime.UtcNow;
            problemDetails.Extensions["correlationId"] = context.TraceIdentifier;

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = problemDetails.Status.Value;
            await context.Response.WriteAsJsonAsync(problemDetails);
           
        }
    }
}