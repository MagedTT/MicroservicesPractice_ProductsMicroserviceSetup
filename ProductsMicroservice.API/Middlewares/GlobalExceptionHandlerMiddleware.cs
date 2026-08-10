using System.Text.Json;
using DataAccessLayer.ErrorModels;
using DataAccessLayer.Exceptions;
using FluentValidation;
using Serilog.Context;

namespace ProductsMicroservice.API.Middlewares;

public class GlobalExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionHandlerMiddleware> _logger;
    public GlobalExceptionHandlerMiddleware(RequestDelegate next, ILogger<GlobalExceptionHandlerMiddleware> logger)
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
        catch (Exception exception)
        {
            await ConvertException(context, exception);
        }
    }

    private async Task ConvertException(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";
        int statusCode = StatusCodes.Status500InternalServerError;
        string message = string.Empty;

        object? validationErrors = null;

        switch (exception)
        {
            case ValidationException validationException:
                statusCode = StatusCodes.Status400BadRequest;
                message = "Validation Errors Occured.";
                validationErrors = validationException.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray()
                    );
                break;

            case NotFoundException notFoundException:
                statusCode = StatusCodes.Status404NotFound;
                message = notFoundException.Message;
                break;

            case JsonException jsonException:
                statusCode = StatusCodes.Status405MethodNotAllowed;
                message = jsonException.Message;
                break;

            case ArgumentNullException argumentNullException:
                statusCode = StatusCodes.Status400BadRequest;
                message = argumentNullException.Message;
                break;

            case BadRequestException badRequestException:
                statusCode = StatusCodes.Status400BadRequest;
                message = badRequestException.Message;
                break;

            default:
                statusCode = StatusCodes.Status500InternalServerError;
                message = exception.Message;
                break;
        }

        if (string.IsNullOrWhiteSpace(message))
            message = exception.Message;

        context.Response.StatusCode = statusCode;

        using (LogContext.PushProperty("StatusCode", statusCode))
        using (LogContext.PushProperty("Message", message))
        {
            _logger.LogError("{ClassName}.{MethodName} Exception Error", nameof(GlobalExceptionHandlerMiddleware), nameof(ConvertException));
        }

        if (validationErrors is not null)
        {
            await context.Response.WriteAsJsonAsync(new
            {
                StatusCode = statusCode,
                Message = message,
                Errors = validationErrors
            });
        }
        else
        {
            await context.Response.WriteAsJsonAsync(new ErrorDetails
            {
                StatusCode = statusCode,
                Message = message
            });
        }
    }
}