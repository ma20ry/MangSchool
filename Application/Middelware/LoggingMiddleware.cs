using Application.Helper;
using Microsoft.AspNetCore.Http;
using Serilog;
using System;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

public class LoggingMiddleware
{
    private readonly RequestDelegate _next;

    public LoggingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Get the controller name from the route values
        var controllerName = context.Request.RouteValues["controller"]?.ToString();

        if (!string.IsNullOrEmpty(controllerName))
        {
            // Set current year and month dynamically
            Datetime.year = DateTime.Now.Year; // This assigns the current date and time to year
            Datetime.Month = DateTime.Now.Month; // This assigns the current date and time to Month

            // Create the log path
            var logPath = $"logs/{Datetime.year}/{Datetime.Month}/{controllerName}/Controller-.txt";

            // Configure Serilog for the specific controller's log
                    Log.Logger = new LoggerConfiguration()
            .MinimumLevel.Debug()
            .WriteTo.File(logPath,
            rollingInterval: RollingInterval.Month,
            outputTemplate: "{Message:lj}{NewLine}")
        .CreateLogger();
        }

     

        // Call the next middleware in the pipeline
        await _next(context);
    }
}
