using BookLibrary.Domain.Common;

namespace BookLibrary.Application.Events;

/// <summary>
/// Абстракція споживача (обробника) певного типу події.
/// </summary>
public interface IEventHandler<in TEvent>
    where TEvent : IDomainEvent
{
    Task HandleAsync(TEvent @event, CancellationToken cancellationToken = default);
}
