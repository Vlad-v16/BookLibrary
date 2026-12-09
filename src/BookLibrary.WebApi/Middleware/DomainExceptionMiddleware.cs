using BookLibrary.Domain.Common;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Middleware;

/// <summary>
/// Глобальна обробка доменних помилок, щоб контролери залишались тонкими
/// та не містили шаблонної логіки перехоплення винятків.
/// </summary>
public sealed class DomainExceptionMiddleware
{
    private readonly RequestDelegate _next;

    public DomainExceptionMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (DomainException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status400BadRequest, "Порушення бізнес-правила", ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            await WriteProblemAsync(context, StatusCodes.Status404NotFound, "Ресурс не знайдено", ex.Message);
        }
    }

    private static Task WriteProblemAsync(HttpContext context, int statusCode, string title, string detail)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/problem+json";

        var problem = new ProblemDetails
        {
            Status = statusCode,
            Title = title,
            Detail = detail
        };

        return context.Response.WriteAsJsonAsync(problem);
    }
}
