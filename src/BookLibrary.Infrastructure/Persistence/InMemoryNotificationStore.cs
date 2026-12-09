using System.Collections.Concurrent;
using BookLibrary.Application.Notifications;

namespace BookLibrary.Infrastructure.Persistence;

/// <summary>
/// In-memory журнал сповіщень, що реалізує розділені інтерфейси INotificationReader та INotificationWriter (ISP).
/// </summary>
public sealed class InMemoryNotificationStore : INotificationReader, INotificationWriter
{
    private readonly ConcurrentQueue<NotificationRecord> _notifications = new();

    public Task AddAsync(NotificationRecord notification, CancellationToken cancellationToken = default)
    {
        _notifications.Enqueue(notification);
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<NotificationRecord>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        IReadOnlyList<NotificationRecord> result = _notifications
            .OrderByDescending(n => n.CreatedAtUtc)
            .ToList();
        return Task.FromResult(result);
    }
}
