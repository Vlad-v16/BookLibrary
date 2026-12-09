using BookLibrary.Application.Caching;
using BookLibrary.Application.Common;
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
    private readonly ICorrelationContext _correlationContext;
    private readonly ICacheMetricsReader _cacheMetricsReader;

    public DiagnosticsController(
        ITransientOperationId transientId,
        IScopedOperationId scopedId,
        ISingletonOperationId singletonId,
        ILifetimeObserver observer,
        ICorrelationContext correlationContext,
        ICacheMetricsReader cacheMetricsReader)
    {
        _transientId = transientId;
        _scopedId = scopedId;
        _singletonId = singletonId;
        _observer = observer;
        _correlationContext = correlationContext;
        _cacheMetricsReader = cacheMetricsReader;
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

    [HttpGet("architecture")]
    public ActionResult GetArchitectureOverview()
    {
        return Ok(new
        {
            ArchitecturalStyle = "Modular Monolith (Clean Architecture + DDD + Event-Driven Design)",
            CorrelationId = _correlationContext.CorrelationId,
            BoundedContexts = new[]
            {
                new { Name = "Catalog", Responsibility = "Управління каталогом книг та доступністю примірників" },
                new { Name = "Lending", Responsibility = "Реєстрація читачів, політики видачі, оформлення і повернення книг" }
            },
            ConsistencyModel = new
            {
                StrongConsistency = "Локальна транзакція SQLite через IUnitOfWork (резерв примірника + запис Loan + OutboxMessage)",
                EventualConsistency = "Асинхронні побічні реакції (Notifications, Analytics) та готовність до брокера через Transactional Outbox"
            },
            DistributedReadinessPatterns = new[]
            {
                "Bounded Context separation via ICatalogGateway (готовий до заміни на HTTP/gRPC клієнт)",
                "Transactional Outbox (таблиця OutboxMessages у SQLite)",
                "End-to-end Request Tracing через заголовок X-Correlation-Id",
                "Fault Isolation у InProcessEventBus для побічних обробників",
                "Distributed Caching (Memcached + Cache-Aside Decorator + Event-Driven Invalidation)"
            }
        });
    }

    [HttpGet("cache")]
    public ActionResult<CacheMetricsSnapshot> GetCacheMetrics()
    {
        return Ok(_cacheMetricsReader.GetSnapshot());
    }
}
