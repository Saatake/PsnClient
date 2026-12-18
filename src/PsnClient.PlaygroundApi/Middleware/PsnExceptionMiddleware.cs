using System.Net;
using System.Text.Json;
using PsnClient.Exceptions;

namespace PsnClient.PlaygroundApi.Middleware;

public sealed class PsnExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PsnExceptionMiddleware> _logger;

    public PsnExceptionMiddleware(RequestDelegate next, ILogger<PsnExceptionMiddleware> logger)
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
        catch (PsnAuthenticationException ex)
        {
            _logger.LogWarning(ex, "PSN authentication error.");
            await WriteErrorAsync(context, StatusCodes.Status401Unauthorized, ex.Message, ex.ErrorCode);
        }
        catch (PsnApiException ex)
        {
            _logger.LogWarning(ex, "PSN upstream API error ({StatusCode}).", ex.StatusCode);
            var statusCode = ex.StatusCode is HttpStatusCode code && (int)code >= 400
                ? (int)code
                : StatusCodes.Status502BadGateway;

            await WriteErrorAsync(context, statusCode, ex.Message, ex.ErrorCode);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Invalid request argument.");
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, ex.Message, errorCode: null);
        }
    }

    private static Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        string message,
        string? errorCode)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var payload = JsonSerializer.Serialize(new
        {
            error = message,
            statusCode,
            errorCode
        });

        return context.Response.WriteAsync(payload);
    }
}
