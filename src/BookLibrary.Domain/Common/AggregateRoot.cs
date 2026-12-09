namespace BookLibrary.Domain.Common;

/// <summary>
/// Корінь агрегату (Aggregate Root) — єдина точка входу для зміни стану агрегату та збереження його інваріантів.
/// </summary>
public abstract class AggregateRoot : Entity
{
    protected AggregateRoot()
    {
    }

    protected AggregateRoot(Guid id) : base(id)
    {
    }
}
