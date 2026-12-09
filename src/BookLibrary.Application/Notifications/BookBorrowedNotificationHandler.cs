using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Споживач (Consumer) події BookBorrowedEvent — формує сповіщення читачу про термін повернення книги.
/// </summary>
public sealed class BookBorrowedNotificationHandler : IEventHandler<BookBorrowedEvent>
{
    private readonly INotificationStore _notificationStore;

    public BookBorrowedNotificationHandler(INotificationStore notificationStore)
    {
        _notificationStore = notificationStore;
    }

    public Task HandleAsync(BookBorrowedEvent @event, CancellationToken cancellationToken = default)
    {
        var notification = new NotificationRecord(
            Guid.NewGuid(),
            @event.MemberEmail,
            nameof(BookBorrowedEvent),
            $"Ви отримали книгу '{@event.BookTitle}'. Термін повернення: {@event.DueAtUtc:yyyy-MM-dd}.",
            DateTime.UtcNow);

        return _notificationStore.AddAsync(notification, cancellationToken);
    }
}
