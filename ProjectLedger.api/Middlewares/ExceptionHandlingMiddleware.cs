using Microsoft.AspNetCore.Mvc;

namespace ProjectLedger.api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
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
        catch (Exception e)
        {
            if (context.Response.HasStarted)
            {
                _logger.LogWarning("Response has already started");
                throw;
            }
            
            _logger.LogError(e, "{Method} {Path}", context.Request.Method, context.Request.Path);
            
            
            ProblemDetails problem = new ProblemDetails()
            {
                Title = "Internal Server Error",
                Status = StatusCodes.Status500InternalServerError,
                Instance = context.Request.Path,
                Detail = "Unexpected error occurred while processing the request."
            };
            problem.Extensions["traceId"] = context.TraceIdentifier;
            
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}