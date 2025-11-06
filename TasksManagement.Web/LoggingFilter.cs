using System.Diagnostics;
using TasksManagement.Domain.Models;
using Microsoft.Extensions.Logging; 

namespace TasksManagement.Web;


public class LoggingFilter : IEndpointFilter
{
     private readonly ILogger<LoggingFilter> _logger;

    public LoggingFilter(ILogger<LoggingFilter> logger)
    {
        _logger = logger;
    }

    public async ValueTask<object?> InvokeAsync(EndpointFilterInvocationContext context, EndpointFilterDelegate next)
    {
        var stopwatch = Stopwatch.StartNew();

        try
        {
            _logger.LogInformation("Handling request: {Method} {Path}",
                context.HttpContext.Request.Method,
                context.HttpContext.Request.Path);

            var response = await next(context);
            stopwatch.Stop();

            _logger.LogInformation("Request handled successfully. Elapsed: {ElapsedMilliseconds}ms",
                stopwatch.ElapsedMilliseconds);

            return response;
        }
        catch (Exception ex)
        {
            stopwatch.Stop();

            _logger.LogError(ex,
                "An error occurred while handling the request. Elapsed: {ElapsedMilliseconds}ms",
                stopwatch.ElapsedMilliseconds);
            return Result.Failure("Internal server error", ErrorCode.ServerError);
            throw;
        }

      
    }
}
