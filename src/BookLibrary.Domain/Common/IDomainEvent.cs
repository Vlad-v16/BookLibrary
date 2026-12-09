namespace BookLibrary.Domain.Common;

/// <summary>
/// Маркерний інтерфейс доменної події, що фіксує факт зміни стану системи в минулому часі.
/// </summary>
public interface IDomainEvent
{
    DateTime OccurredAtUtc { get; }
}
