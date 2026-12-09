using BookLibrary.Application.Events;
using BookLibrary.Domain.Common;

namespace BookLibrary.Infrastructure.Events;

/// <summary>
/// In-process реалізація шини подій: знаходить усіх зареєстрованих споживачів IEventHandler&lt;TEvent&gt;
/// через DI-контейнер та передає їм опубліковану подію без прямих залежностей від ініціатора.
/// </summary>
public sealed class InProcessEventBus : IEventBus
{
    private readonly IServiceProvider _serviceProvider;

    public InProcessEventBus(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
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
            await handler.HandleAsync(@event, cancellationToken);
        }
    }
}
