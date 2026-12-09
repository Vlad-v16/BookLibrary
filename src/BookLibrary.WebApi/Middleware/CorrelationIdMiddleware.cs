using BookLibrary.Application.Common;

namespace BookLibrary.WebApi.Middleware;

/// <summary>
/// Middleware для підтримки наскрізного заголовка X-Correlation-Id.
/// Забезпечує трасування операцій та інтеграційних подій при переході до розподіленої архітектури.
/// </summary>
public sealed class CorrelationIdMiddleware
{
    public const string HeaderName = "X-Correlation-Id";

    private readonly RequestDelegate _next;

    public CorrelationIdMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context, ICorrelationContext correlationContext)
    {
        if (context.Request.Headers.TryGetValue(HeaderName, out var incomingHeader)
            && !string.IsNullOrWhiteSpace(incomingHeader))
        {
            correlationContext.SetCorrelationId(incomingHeader.ToString());
        }

        context.Response.OnStarting(() =>
        {
            context.Response.Headers[HeaderName] = correlationContext.CorrelationId;
            return Task.CompletedTask;
        });

        await _next(context);
    }
}
