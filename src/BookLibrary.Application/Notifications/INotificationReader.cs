namespace BookLibrary.Application.Notifications;

public sealed record NotificationRecord(
    Guid Id,
    string Recipient,
    string EventType,
    string Message,
    DateTime CreatedAtUtc);

/// <summary>
/// Вузькоспеціалізований інтерфейс лише для читання сповіщень (Interface Segregation Principle).
/// Використовується ActivityController, якому не потрібні права на запис.
/// </summary>
public interface INotificationReader
{
    Task<IReadOnlyList<NotificationRecord>> GetAllAsync(CancellationToken cancellationToken = default);
}
