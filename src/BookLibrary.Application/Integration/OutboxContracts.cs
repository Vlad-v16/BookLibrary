using BookLibrary.Domain.Common;

namespace BookLibrary.Application.Integration;

/// <summary>
/// DTO запису журналу Transactional Outbox для надійної доставки інтеграційних подій.
/// </summary>
public sealed record OutboxMessageDto(
    Guid Id,
    string EventType,
    string PayloadJson,
    string CorrelationId,
    DateTime OccurredAtUtc,
    DateTime? ProcessedAtUtc,
    bool IsProcessed);

/// <summary>
/// Інтерфейс запису в Transactional Outbox (ISP).
/// Повідомлення додається в ту саму транзакцію БД, що й основні бізнес-зміни.
/// </summary>
public interface IOutboxWriter
{
    Task<Guid> EnqueueAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent;

    Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default);
}

/// <summary>
/// Інтерфейс читання журналу Outbox для моніторингу та діагностики (ISP).
/// </summary>
public interface IOutboxReader
{
    Task<IReadOnlyList<OutboxMessageDto>> GetAllAsync(CancellationToken cancellationToken = default);
}
