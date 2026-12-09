using BookLibrary.Application.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace BookLibrary.WebApi.Controllers;

/// <summary>
/// Діагностичний контролер для наочної перевірки життєвих циклів DI:
/// Transient (різні в межах запиту), Scoped (однакові в межах запиту, різні між запитами), Singleton (однакові завжди).
/// </summary>
[ApiController]
[Route("api/diagnostics")]
public sealed class DiagnosticsController : ControllerBase
{
    private readonly ITransientOperationId _transientId;
    private readonly IScopedOperationId _scopedId;
    private readonly ISingletonOperationId _singletonId;
    private readonly ILifetimeObserver _observer;

    public DiagnosticsController(
        ITransientOperationId transientId,
        IScopedOperationId scopedId,
        ISingletonOperationId singletonId,
        ILifetimeObserver observer)
    {
        _transientId = transientId;
        _scopedId = scopedId;
        _singletonId = singletonId;
        _observer = observer;
    }

    [HttpGet("lifetimes")]
    public ActionResult<LifetimesReport> GetLifetimes()
    {
        var report = new LifetimesReport(
            Transient: new LifetimeComparison(
                _transientId.InstanceId,
                _observer.TransientId,
                _transientId.InstanceId == _observer.TransientId),
            Scoped: new LifetimeComparison(
                _scopedId.InstanceId,
                _observer.ScopedId,
                _scopedId.InstanceId == _observer.ScopedId),
            Singleton: new LifetimeComparison(
                _singletonId.InstanceId,
                _observer.SingletonId,
                _singletonId.InstanceId == _observer.SingletonId));

        return Ok(report);
    }
}
