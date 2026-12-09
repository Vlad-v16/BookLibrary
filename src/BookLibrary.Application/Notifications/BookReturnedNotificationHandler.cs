using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Споживач (Consumer) події BookReturnedEvent — залежить лише від INotificationWriter (ISP) та IDateTimeProvider (DIP).
/// </summary>
public sealed class BookReturnedNotificationHandler : IEventHandler<BookReturnedEvent>
{
    private readonly INotificationWriter _notificationWriter;
    private readonly IDateTimeProvider _dateTimeProvider;

    public BookReturnedNotificationHandler(
        INotificationWriter notificationWriter,
        IDateTimeProvider dateTimeProvider)
    {
        _notificationWriter = notificationWriter;
        _dateTimeProvider = dateTimeProvider;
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
            _dateTimeProvider.UtcNow);

        return _notificationWriter.AddAsync(notification, cancellationToken);
    }
}
