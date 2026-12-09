namespace BookLibrary.Application.Notifications;

/// <summary>
/// Вузькоспеціалізований інтерфейс лише для запису сповіщень (Interface Segregation Principle).
/// Використовується обробниками подій, яким не потрібне читання всього журналу.
/// </summary>
public interface INotificationWriter
{
    Task AddAsync(NotificationRecord notification, CancellationToken cancellationToken = default);
}
