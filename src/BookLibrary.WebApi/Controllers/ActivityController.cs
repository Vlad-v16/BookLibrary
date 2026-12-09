using BookLibrary.Application.Analytics;
using BookLibrary.Application.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Тонкий контролер для перегляду результатів подієво-орієнтованої обробки (сповіщень та аналітики).
/// </summary>
[ApiController]
[Route("api/activity")]
public sealed class ActivityController : ControllerBase
{
    private readonly INotificationStore _notificationStore;
    private readonly ILibraryAnalyticsStore _analyticsStore;

    public ActivityController(
        INotificationStore notificationStore,
        ILibraryAnalyticsStore analyticsStore)
    {
        _notificationStore = notificationStore;
        _analyticsStore = analyticsStore;
    }

    [HttpGet("notifications")]
    public async Task<ActionResult<IReadOnlyList<NotificationRecord>>> GetNotifications(
        CancellationToken cancellationToken)
    {
        var notifications = await _notificationStore.GetAllAsync(cancellationToken);
        return Ok(notifications);
    }

    [HttpGet("analytics")]
    public async Task<ActionResult<LibraryAnalyticsSnapshot>> GetAnalytics(CancellationToken cancellationToken)
    {
        var snapshot = await _analyticsStore.GetSnapshotAsync(cancellationToken);
        return Ok(snapshot);
    }
}
