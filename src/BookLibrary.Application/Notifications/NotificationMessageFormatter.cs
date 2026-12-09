using BookLibrary.Domain.Lending.Events;

namespace BookLibrary.Application.Notifications;

/// <summary>
/// Легковаговий stateless-компонент для форматування текстів сповіщень.
/// Реєструється в DI-контейнері з життєвим циклом Transient.
/// </summary>
public interface INotificationMessageFormatter
{
    string FormatBookBorrowed(BookBorrowedEvent @event);
    string FormatBookReturned(BookReturnedEvent @event);
}

public sealed class NotificationMessageFormatter : INotificationMessageFormatter
{
    public string FormatBookBorrowed(BookBorrowedEvent @event) =>
        $"Ви отримали книгу '{@event.BookTitle}'. Термін повернення: {@event.DueAtUtc:yyyy-MM-dd}.";

    public string FormatBookReturned(BookReturnedEvent @event)
    {
        var overdueNote = @event.WasOverdue
            ? " (повернено із запізненням)"
            : " (повернено вчасно)";

        return $"Книгу '{@event.BookTitle}' успішно повернуто до бібліотеки{overdueNote}.";
    }
}
