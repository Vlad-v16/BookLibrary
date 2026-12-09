using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Споживач (Consumer) події BookBorrowedEvent — залежить лише від INotificationWriter (ISP) та IDateTimeProvider (DIP).
/// </summary>
public sealed class BookBorrowedNotificationHandler : IEventHandler<BookBorrowedEvent>
{
    private readonly INotificationWriter _notificationWriter;
    private readonly IDateTimeProvider _dateTimeProvider;

    public BookBorrowedNotificationHandler(
        INotificationWriter notificationWriter,
        IDateTimeProvider dateTimeProvider)
    {
        _notificationWriter = notificationWriter;
        _dateTimeProvider = dateTimeProvider;
    }

    public Task HandleAsync(BookBorrowedEvent @event, CancellationToken cancellationToken = default)
    {
        var notification = new NotificationRecord(
            Guid.NewGuid(),
            @event.MemberEmail,
            nameof(BookBorrowedEvent),
            $"Ви отримали книгу '{@event.BookTitle}'. Термін повернення: {@event.DueAtUtc:yyyy-MM-dd}.",
            _dateTimeProvider.UtcNow);

        return _notificationWriter.AddAsync(notification, cancellationToken);
    }
}
