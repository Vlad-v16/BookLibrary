using BookLibrary.Application.Analytics;
using BookLibrary.Application.Integration;
using BookLibrary.Application.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для перегляду результатів подій та журналу Transactional Outbox (ISP — лише Read-інтерфейси).
/// </summary>
[ApiController]
[Route("api/activity")]
public sealed class ActivityController : ControllerBase
{
    private readonly INotificationReader _notificationReader;
    private readonly ILibraryAnalyticsReader _analyticsReader;
    private readonly IOutboxReader _outboxReader;

    public ActivityController(
        INotificationReader notificationReader,
        ILibraryAnalyticsReader analyticsReader,
        IOutboxReader outboxReader)
    {
        _notificationReader = notificationReader;
        _analyticsReader = analyticsReader;
        _outboxReader = outboxReader;
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<IReadOnlyList<NotificationRecord>>> GetNotifications(
        CancellationToken cancellationToken)
    {
        var notifications = await _notificationReader.GetAllAsync(cancellationToken);
        return Ok(notifications);
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<LibraryAnalyticsSnapshot>> GetAnalytics(CancellationToken cancellationToken)
    {
        var snapshot = await _analyticsReader.GetSnapshotAsync(cancellationToken);
        return Ok(snapshot);
    }

    [HttpGet("outbox")]
    public async Task<ActionResult<IReadOnlyList<OutboxMessageDto>>> GetOutboxMessages(
        CancellationToken cancellationToken)
    {
        var messages = await _outboxReader.GetAllAsync(cancellationToken);
        return Ok(messages);
    }
}
