using BookLibrary.Domain.Common;

namespace BookLibrary.Application.Events;

/// <summary>
/// Абстракція шини подій для публікації доменних подій без знання про їх споживачів.
/// </summary>
public interface IEventBus
{
    Task PublishAsync<TEvent>(TEvent @event, CancellationToken cancellationToken = default)
        where TEvent : IDomainEvent;
}
