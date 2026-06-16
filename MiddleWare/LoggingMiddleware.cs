using System.Diagnostics;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<LoggingMiddleware> _logger;

    public LoggingMiddleware(RequestDelegate next, ILogger<LoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        var watch = Stopwatch.StartNew();

        _logger.LogInformation($"Request: {context.Request.Method} {context.Request.Path}");

        await _next(context);

        watch.Stop();

        _logger.LogInformation($"Response: {context.Response.StatusCode} in {watch.ElapsedMilliseconds}ms");
    }
}