using System.Text;
using System.Text.Json;
using ValetaxTest.Data;
using ValetaxTest.Exceptions;
using ValetaxTest.Models;

namespace ValetaxTest.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, ApplicationDbContext dbContext)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, dbContext, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, ApplicationDbContext dbContext, Exception exception)
    {
        var eventId = DateTimeOffset.UtcNow.Ticks;

        string bodyContent = await ReadRequestBodyAsync(context);

        var exceptionLog = new ExceptionLog
        {
            EventId = eventId,
            CreatedAt = DateTime.UtcNow,
            ExceptionType = exception.GetType().Name,
            Message = exception.Message,
            StackTrace = exception.StackTrace,
            QueryParameters = SerializeQueryParameters(context.Request.Query),
            BodyParameters = bodyContent,
            RequestMethod = context.Request.Method,
            RequestPath = context.Request.Path
        };

        try
        {
            dbContext.ExceptionLogs.Add(exceptionLog);
            await dbContext.SaveChangesAsync();
        }
        catch (Exception dbEx)
        {
            _logger.LogError(dbEx, "Failed to save exception log to database");
        }

        context.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Response.ContentType = "application/json";

        object responseObject;

        if (exception is SecureException)
        {
            responseObject = new
            {
                type = "Secure",
                id = eventId.ToString(),
                data = new
                {
                    message = exception.Message
                }
            };
        }
        else
        {
            responseObject = new
            {
                type = "Exception",
                id = eventId.ToString(),
                data = new
                {
                    message = $"Internal server error ID = {eventId}"
                }
            };
        }

        var jsonResponse = JsonSerializer.Serialize(responseObject, new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        });

        await context.Response.WriteAsync(jsonResponse);
    }

    private async Task<string> ReadRequestBodyAsync(HttpContext context)
    {
        try
        {
            context.Request.EnableBuffering();
            context.Request.Body.Position = 0;

            using var reader = new StreamReader(
                context.Request.Body,
                encoding: Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                leaveOpen: true);

            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            return body;
        }
        catch
        {
            return string.Empty;
        }
    }

    private string SerializeQueryParameters(IQueryCollection query)
    {
        var queryDict = query.ToDictionary(
            kvp => kvp.Key,
            kvp => kvp.Value.ToString()
        );

        return JsonSerializer.Serialize(queryDict);
    }
}
