using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Споживач (Consumer) події BookReturnedEvent — отримує всі залежності через конструктор (DI).
/// </summary>
public sealed class BookReturnedNotificationHandler : IEventHandler<BookReturnedEvent>
{
    private readonly INotificationWriter _notificationWriter;
    private readonly INotificationMessageFormatter _messageFormatter;
    private readonly IDateTimeProvider _dateTimeProvider;

    public BookReturnedNotificationHandler(
        INotificationWriter notificationWriter,
        INotificationMessageFormatter messageFormatter,
        IDateTimeProvider dateTimeProvider)
    {
        _notificationWriter = notificationWriter;
        _messageFormatter = messageFormatter;
        _dateTimeProvider = dateTimeProvider;
    }

    public Task HandleAsync(BookReturnedEvent @event, CancellationToken cancellationToken = default)
    {
        var notification = new NotificationRecord(
            Guid.NewGuid(),
            $"member:{@event.MemberId}",
            nameof(BookReturnedEvent),
            _messageFormatter.FormatBookReturned(@event),
            _dateTimeProvider.UtcNow);

        return _notificationWriter.AddAsync(notification, cancellationToken);
    }
}
