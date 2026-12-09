namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// Інфраструктурна сутність для шаблону Transactional Outbox (таблиця OutboxMessages у SQLite).
/// Забезпечує надійну доставку інтеграційних подій без проблеми подвійного запису (dual-write).
/// </summary>
public sealed class OutboxMessage
{
    public Guid Id { get; set; }
    public string EventType { get; set; } = string.Empty;
    public string PayloadJson { get; set; } = string.Empty;
    public string CorrelationId { get; set; } = string.Empty;
    public DateTime OccurredAtUtc { get; set; }
    public DateTime? ProcessedAtUtc { get; set; }
}
