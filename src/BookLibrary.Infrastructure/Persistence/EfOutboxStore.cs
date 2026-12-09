using System.Text.Json;
using BookLibrary.Application.Common;
using BookLibrary.Application.Integration;
using BookLibrary.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// EF Core реалізація Transactional Outbox (IOutboxWriter + IOutboxReader).
/// EnqueueAsync лише додає повідомлення в поточний DbContext, тому воно фіксується однією транзакцією з бізнес-даними.
/// </summary>
public sealed class EfOutboxStore : IOutboxWriter, IOutboxReader
{
    private readonly BookLibraryDbContext _dbContext;
    private readonly ICorrelationContext _correlationContext;
    private readonly IDateTimeProvider _dateTimeProvider;

    public EfOutboxStore(
        BookLibraryDbContext dbContext,
        ICorrelationContext correlationContext,
        IDateTimeProvider dateTimeProvider)
    {
        _dbContext = dbContext;
        _correlationContext = correlationContext;
        _dateTimeProvider = dateTimeProvider;
    }

    public async Task<Guid> EnqueueAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent
    {
        var message = new OutboxMessage
        {
            Id = Guid.NewGuid(),
            EventType = typeof(TEvent).Name,
            PayloadJson = JsonSerializer.Serialize(@event),
            CorrelationId = _correlationContext.CorrelationId,
            OccurredAtUtc = @event.OccurredAtUtc,
            ProcessedAtUtc = null
        };

        await _dbContext.OutboxMessages.AddAsync(message, cancellationToken);
        return message.Id;
    }

    public async Task MarkAsProcessedAsync(Guid messageId, CancellationToken cancellationToken = default)
    {
        var message = await _dbContext.OutboxMessages
            .FirstOrDefaultAsync(o => o.Id == messageId, cancellationToken);

        if (message is not null)
        {
            message.ProcessedAtUtc = _dateTimeProvider.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);
        }
    }

    public async Task<IReadOnlyList<OutboxMessageDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var messages = await _dbContext.OutboxMessages
            .AsNoTracking()
            .OrderByDescending(o => o.OccurredAtUtc)
            .ToListAsync(cancellationToken);

        return messages
            .Select(o => new OutboxMessageDto(
                o.Id,
                o.EventType,
                o.PayloadJson,
                o.CorrelationId,
                o.OccurredAtUtc,
                o.ProcessedAtUtc,
                o.ProcessedAtUtc.HasValue))
            .ToList();
    }
}
