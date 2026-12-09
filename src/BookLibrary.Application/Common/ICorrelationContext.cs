namespace BookLibrary.Application.Common;

/// <summary>
/// Контекст наскрізного ідентифікатора кореляції (Correlation ID) для трасування запитів та подій
/// у розподілених і подієво-орієнтованих системах (Scoped на HTTP-запит).
/// </summary>
public interface ICorrelationContext
{
    string CorrelationId { get; }
    void SetCorrelationId(string correlationId);
}

public sealed class CorrelationContext : ICorrelationContext
{
    public string CorrelationId { get; private set; } = Guid.NewGuid().ToString("N");

    public void SetCorrelationId(string correlationId)
    {
        if (!string.IsNullOrWhiteSpace(correlationId))
        {
            CorrelationId = correlationId.Trim();
        }
    }
}
