using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Споживач (Consumer) події BookBorrowedEvent — отримує всі залежності через конструктор (DI).
/// </summary>
public sealed class BookBorrowedNotificationHandler : IEventHandler<BookBorrowedEvent>
{
    private readonly INotificationWriter _notificationWriter;
    private readonly INotificationMessageFormatter _messageFormatter;
    private readonly IDateTimeProvider _dateTimeProvider;

    public BookBorrowedNotificationHandler(
        INotificationWriter notificationWriter,
        INotificationMessageFormatter messageFormatter,
        IDateTimeProvider dateTimeProvider)
    {
        _notificationWriter = notificationWriter;
        _messageFormatter = messageFormatter;
        _dateTimeProvider = dateTimeProvider;
    }

    public Task HandleAsync(BookBorrowedEvent @event, CancellationToken cancellationToken = default)
    {
        var notification = new NotificationRecord(
            Guid.NewGuid(),
            @event.MemberEmail,
            nameof(BookBorrowedEvent),
            _messageFormatter.FormatBookBorrowed(@event),
            _dateTimeProvider.UtcNow);

        return _notificationWriter.AddAsync(notification, cancellationToken);
    }
}
