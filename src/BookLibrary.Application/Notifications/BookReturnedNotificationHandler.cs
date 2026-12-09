using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Споживач (Consumer) події BookReturnedEvent — формує підтвердження про повернення книги.
/// </summary>
public sealed class BookReturnedNotificationHandler : IEventHandler<BookReturnedEvent>
{
    private readonly INotificationStore _notificationStore;

    public BookReturnedNotificationHandler(INotificationStore notificationStore)
    {
        _notificationStore = notificationStore;
    }

    public Task HandleAsync(BookReturnedEvent @event, CancellationToken cancellationToken = default)
    {
        var overdueNote = @event.WasOverdue
            ? " (повернено із запізненням)"
            : " (повернено вчасно)";

        var notification = new NotificationRecord(
            Guid.NewGuid(),
            $"member:{@event.MemberId}",
            nameof(BookReturnedEvent),
            $"Книгу '{@event.BookTitle}' успішно повернуто до бібліотеки{overdueNote}.",
            DateTime.UtcNow);

        return _notificationStore.AddAsync(notification, cancellationToken);
    }
}
