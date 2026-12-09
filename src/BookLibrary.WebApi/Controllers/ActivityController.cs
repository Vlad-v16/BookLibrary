using BookLibrary.Application.Analytics;
using BookLibrary.Application.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для перегляду результатів подій (залежить лише від Read-інтерфейсів — ISP).
/// </summary>
[ApiController]
[Route("api/activity")]
public sealed class ActivityController : ControllerBase
{
    private readonly INotificationReader _notificationReader;
    private readonly ILibraryAnalyticsReader _analyticsReader;

    public ActivityController(
        INotificationReader notificationReader,
        ILibraryAnalyticsReader analyticsReader)
    {
        _notificationReader = notificationReader;
        _analyticsReader = analyticsReader;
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
}
