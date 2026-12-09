namespace BookLibrary.Application.Diagnostics;

/// <summary>
/// Інтерфейси-маркери для наочної демонстрації трьох життєвих циклів DI (Transient, Scoped, Singleton).
/// </summary>
public interface ITransientOperationId
{
    Guid InstanceId { get; }
}

public interface IScopedOperationId
{
    Guid InstanceId { get; }
}

public interface ISingletonOperationId
{
    Guid InstanceId { get; }
}

public sealed class OperationIdInstance :
    ITransientOperationId,
    IScopedOperationId,
    ISingletonOperationId
{
    public Guid InstanceId { get; } = Guid.NewGuid();
}

public sealed record LifetimeComparison(
    Guid FirstResolutionId,
    Guid SecondResolutionId,
    bool SameWithinRequest);

public sealed record LifetimesReport(
    LifetimeComparison Transient,
    LifetimeComparison Scoped,
    LifetimeComparison Singleton);

/// <summary>
/// Сервіс-спостерігач, який отримує окремий набір залежностей у межах того самого HTTP-запиту,
/// щоб порівняти їх ідентифікатори з екземплярами в контролері.
/// </summary>
public interface ILifetimeObserver
{
    Guid TransientId { get; }
    Guid ScopedId { get; }
    Guid SingletonId { get; }
}

public sealed class LifetimeObserver : ILifetimeObserver
{
    public Guid TransientId { get; }
    public Guid ScopedId { get; }
    public Guid SingletonId { get; }

    public LifetimeObserver(
        ITransientOperationId transientId,
        IScopedOperationId scopedId,
        ISingletonOperationId singletonId)
    {
        TransientId = transientId.InstanceId;
        ScopedId = scopedId.InstanceId;
        SingletonId = singletonId.InstanceId;
    }
}
