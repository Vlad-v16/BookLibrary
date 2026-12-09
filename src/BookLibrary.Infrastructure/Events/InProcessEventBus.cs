using BookLibrary.Application.Common;
using BookLibrary.Application.Events;
using BookLibrary.Domain.Common;
using Microsoft.Extensions.Logging;

namespace BookLibrary.Infrastructure.Events;

/// <summary>
/// Відмовостійка in-process реалізація шини подій (ПР №7):
/// ізолює збої окремих споживачів та логує виконання з наскрізним CorrelationId.
/// </summary>
public sealed class InProcessEventBus : IEventBus
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ICorrelationContext _correlationContext;
    private readonly ILogger<InProcessEventBus> _logger;

    public InProcessEventBus(
        IServiceProvider serviceProvider,
        ICorrelationContext correlationContext,
        ILogger<InProcessEventBus> logger)
    {
        _serviceProvider = serviceProvider;
        _correlationContext = correlationContext;
        _logger = logger;
    }

    public async Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent
    {
        if (_serviceProvider.GetService(typeof(IEnumerable<IEventHandler<TEvent>>))
            is not IEnumerable<IEventHandler<TEvent>> handlers)
        {
            return;
        }

        foreach (var handler in handlers)
        {
            try
            {
                await handler.HandleAsync(@event, cancellationToken);
            }
            catch (Exception ex)
            {
                // Ізоляція збою: помилка одного побічного обробника не перериває інші обробники події
                _logger.LogError(
                    ex,
                    "Помилка обробника {Handler} для події {EventType} (CorrelationId: {CorrelationId})",
                    handler.GetType().Name,
                    typeof(TEvent).Name,
                    _correlationContext.CorrelationId);
            }
        }
    }
}
