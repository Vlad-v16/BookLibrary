namespace BookLibrary.Application.Notifications;

public sealed record NotificationRecord(
    Guid Id,
    string Recipient,
    string EventType,
    string Message,
    DateTime CreatedAtUtc);

/// <summary>
/// Абстракція журналу сповіщень, які формуються у відповідь на події системи.
/// </summary>
public interface INotificationStore
{
    Task AddAsync(NotificationRecord notification, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<NotificationRecord>> GetAllAsync(CancellationToken cancellationToken = default);
}
